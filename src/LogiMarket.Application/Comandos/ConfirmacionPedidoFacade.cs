// PATRÓN: Facade (estructural) — fachada de la operación más crítica del sistema.
// POR QUÉ: ofrece UNA operación (ConfirmarAsync) que coordina autorización, cadena de validación, cobro
// simulado (Proxy->Decorator->Adapter), persistencia atómica de stock/pedido/pago/Outbox y publicación posterior.
// NO contiene SQL (usa puertos) ni reglas de descuento (están en Strategy/Cotizador): solo orquesta.
//
// CONSISTENCIA: se valida y se cobra FUERA de la transacción de BD (las auditorías del Decorator usan otra
// conexión). Luego una transacción única descuenta stock, registra el pago, cambia el estado y guarda el Outbox.
// Si esa transacción falla (concurrencia/duplicado), se compensa con un reembolso simulado: nunca queda un
// cobro aprobado sin pedido pagado, ni un descuento de stock sin cobro (SAGA local).
using LogiMarket.Application.Common;
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Metricas;
using LogiMarket.Application.Pagos;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Application.Validacion;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Comandos;

public sealed class ConfirmacionPedidoFacade
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IProductoRepositorio _productos;
    private readonly IMovimientoRepositorio _movimientos;
    private readonly IPagoRepositorio _pagos;
    private readonly IOutboxRepositorio _outbox;
    private readonly IUnitOfWork _uow;
    private readonly PipelineValidacionPedido _pipeline;
    private readonly IPasarelaPago _pasarela;
    private readonly IPasarelaReembolso _reembolso;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly ProcesadorOutbox _procesador;
    private readonly MetricasSesion _metricas;
    private readonly IRegistradorAuditoria _auditoria;

    public ConfirmacionPedidoFacade(IAutorizador aut, IPedidoRepositorio pedidos, IProductoRepositorio productos,
        IMovimientoRepositorio movimientos, IPagoRepositorio pagos, IOutboxRepositorio outbox, IUnitOfWork uow,
        PipelineValidacionPedido pipeline, IPasarelaPago pasarela, IPasarelaReembolso reembolso, ISesionUsuario sesion,
        IReloj reloj, ProcesadorOutbox procesador, MetricasSesion metricas, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _pedidos = pedidos; _productos = productos; _movimientos = movimientos; _pagos = pagos;
        _outbox = outbox; _uow = uow; _pipeline = pipeline; _pasarela = pasarela; _reembolso = reembolso;
        _sesion = sesion; _reloj = reloj; _procesador = procesador; _metricas = metricas; _auditoria = auditoria;
    }

    public async Task<Resultado<ConfirmacionPedidoDto>> ConfirmarAsync(Guid pedidoId, string claveIdempotencia)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.CobrarPedido);
            if (string.IsNullOrWhiteSpace(claveIdempotencia))
                return await RechazarAsync("La clave de idempotencia es obligatoria.");

            // 1) Idempotencia: misma clave => devuelve el resultado original, sin segundo cobro.
            var previo = await _pagos.ObtenerPorClaveAsync(claveIdempotencia);
            if (previo is not null) return await ResultadoOriginalAsync(previo);

            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return await RechazarAsync("Pedido no encontrado.");
            if (pedido.Estado is not (EstadoPedido.Borrador or EstadoPedido.Validado))
                return await RechazarAsync($"El pedido {pedido.Numero} está {pedido.Estado.ToString().ToUpperInvariant()} y no puede cobrarse.");

            // 2) Chain of Responsibility: cliente -> líneas -> stock -> condiciones.
            var requerimientos = pedido.RequerimientosFisicos();
            var productos = await _productos.ObtenerPorSkusAsync(requerimientos.Keys);
            var ctx = new ContextoValidacion(pedido.Cliente, requerimientos, productos.ToDictionary(p => p.Sku, p => p.Stock),
                                             _aut.Puede(Permiso.CobrarPedido));
            var validacion = _pipeline.Validar(ctx);
            if (!validacion.Valido) return await RechazarAsync($"[{validacion.Eslabon}] {validacion.Mensaje}");

            // 3) Cobro simulado: IPasarelaPago = Proxy -> Decorator -> Adapter/Proveedor.
            var total = pedido.Total;
            var cobro = await _pasarela.CobrarAsync(total, claveIdempotencia);
            if (!cobro.Aprobado) return await RechazarAsync($"Cobro rechazado ({cobro.Proveedor}): {cobro.Mensaje}");

            // 4) Transacción única: stock + movimientos + pago + estado + Outbox.
            //    Ante un conflicto de concurrencia transitorio (p. ej. SQLite ocupado) se reintenta con datos frescos;
            //    si el conflicto es real (stock agotado por otro cobro) el reintento lo detecta y se compensa.
            Pago pago;
            try
            {
                pago = await PersistirConReintentosAsync(pedido.Id, requerimientos, cobro, claveIdempotencia);
            }
            catch (Exception ex)
            {
                await CompensarAsync(cobro, total);   // el cobro aprobado se revierte: no queda huérfano
                if (ex is DuplicadoException && await _pagos.ObtenerPorClaveAsync(claveIdempotencia) is { } ya)
                    return await ResultadoOriginalAsync(ya);
                return await RechazarAsync(ex is ConcurrenciaException
                    ? "Otra operación modificó el inventario al mismo tiempo; el cobro fue revertido. Reintente."
                    : ex.Message);
            }

            // 5) Postconfirmación: publica eventos del Outbox (Observer). Un fallo aquí NO afecta al cobro.
            await _procesador.ProcesarSinFallarAsync();
            var final = await _pedidos.ObtenerAsync(pedidoId) ?? pedido;
            return Resultado<ConfirmacionPedidoDto>.Ok(
                new ConfirmacionPedidoDto(final.Id, final.Numero, final.Total, pago.Referencia, final.Estado.ToString().ToUpperInvariant()),
                $"Pedido {final.Numero} pagado: USD {Dinero.Formato(final.Total)}.");
        }
        catch (AccesoDenegadoException ex) { return Resultado<ConfirmacionPedidoDto>.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return await RechazarAsync(ex.Message); }
        catch (Exception ex) { return await RechazarAsync($"Error al confirmar: {ex.Message}"); }
    }

    private async Task<Pago> PersistirConReintentosAsync(Guid pedidoId, Dictionary<string, int> requerimientos, ResultadoCobro cobro, string clave)
    {
        const int maximo = 4;
        for (var intento = 1; ; intento++)
        {
            try { return await _uow.EjecutarEnTransaccionAsync(() => PersistirAsync(pedidoId, requerimientos, cobro, clave)); }
            catch (ConcurrenciaException) when (intento < maximo) { await Task.Delay(40 * intento); }
        }
    }

    private async Task<Pago> PersistirAsync(Guid pedidoId, Dictionary<string, int> requerimientos, ResultadoCobro cobro, string clave)
    {
        var ahora = _reloj.Ahora;
        var usuario = _sesion.Actual?.Nombre ?? "sistema";
        var pedido = await _pedidos.ObtenerAsync(pedidoId) ?? throw new ReglaNegocioException("Pedido no encontrado.");
        var productos = await _productos.ObtenerPorSkusAsync(requerimientos.Keys);
        if (productos.Count != requerimientos.Count) throw new ReglaNegocioException("Algún SKU del pedido ya no existe en el catálogo.");

        foreach (var p in productos)
        {
            var cantidad = requerimientos[p.Sku];
            p.DescontarStock(cantidad);   // invariante de dominio: nunca stock negativo
            await _movimientos.AgregarAsync(new MovimientoInventario(p.Sku, -cantidad, "VENTA", pedido.Numero, ahora, usuario));
        }
        if (pedido.Estado == EstadoPedido.Borrador) pedido.Validar(ahora, usuario);
        pedido.MarcarPagado(ahora, usuario);   // State: solo VALIDADO -> PAGADO

        var pago = new Pago(pedido.Id, cobro.Referencia, clave, pedido.Total, cobro.Proveedor, ahora);
        await _pagos.AgregarAsync(pago);
        var evento = new PedidoPagadoEvento
        {
            PedidoId = pedido.Id, Numero = pedido.Numero, Cliente = pedido.Cliente?.Nombre ?? "",
            Contacto = OutboxEventos.Contacto(pedido.Cliente), Total = pedido.Total
        };
        await _outbox.AgregarAsync(OutboxEventos.Crear(evento, ahora));
        await _uow.GuardarCambiosAsync();
        return pago;
    }

    private async Task CompensarAsync(ResultadoCobro cobro, decimal monto)
    {
        try
        {
            var r = await _reembolso.ReembolsarAsync(monto, cobro.Referencia);
            await _auditoria.RegistrarAsync("PAGO", "COBRO_COMPENSADO", $"Cobro {cobro.Referencia} revertido ({r.Referencia}).");
        }
        catch (Exception ex)
        {
            await _auditoria.RegistrarAsync("PAGO", "COMPENSACION_FALLIDA", $"{cobro.Referencia}: {ex.Message}");
        }
    }

    private async Task<Resultado<ConfirmacionPedidoDto>> ResultadoOriginalAsync(Pago pago)
    {
        var pedido = await _pedidos.ObtenerAsync(pago.PedidoId);
        return Resultado<ConfirmacionPedidoDto>.Ok(
            new ConfirmacionPedidoDto(pago.PedidoId, pedido?.Numero ?? "", pago.Monto, pago.Referencia, pedido?.Estado.ToString().ToUpperInvariant() ?? ""),
            "Operación ya procesada: se devuelve el resultado original (sin cobro doble).");
    }

    private async Task<Resultado<ConfirmacionPedidoDto>> RechazarAsync(string mensaje)
    {
        _metricas.RegistrarRechazo();
        await _auditoria.RegistrarAsync("NEGOCIO", "CONFIRMACION_RECHAZADA", mensaje);
        return Resultado<ConfirmacionPedidoDto>.Fallo(mensaje);
    }
}
