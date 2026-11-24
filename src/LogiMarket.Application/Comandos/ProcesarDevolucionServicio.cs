// ROL: receptor del comando ProcesarDevolucion. Usa el Template Method del dominio (ProcesoDevolucionBase)
// y aplica sus efectos (reintegro de stock, reembolso simulado, devolución, Outbox) en UNA transacción.
// Si la solicitud no es elegible el dominio lanza antes de tocar nada: sin stock ni reembolso.
using LogiMarket.Application.Common;
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Pagos;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Devoluciones;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Comandos;

public sealed class ProcesarDevolucionServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IPagoRepositorio _pagos;
    private readonly IProductoRepositorio _productos;
    private readonly IMovimientoRepositorio _movimientos;
    private readonly IDevolucionRepositorio _devoluciones;
    private readonly IOutboxRepositorio _outbox;
    private readonly IUnitOfWork _uow;
    private readonly IPasarelaReembolso _reembolso;
    private readonly IReadOnlyList<ProcesoDevolucionBase> _procesos;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly ProcesadorOutbox _procesador;
    private readonly IRegistradorAuditoria _auditoria;

    public ProcesarDevolucionServicio(IAutorizador aut, IPedidoRepositorio pedidos, IPagoRepositorio pagos,
        IProductoRepositorio productos, IMovimientoRepositorio movimientos, IDevolucionRepositorio devoluciones,
        IOutboxRepositorio outbox, IUnitOfWork uow, IPasarelaReembolso reembolso, IEnumerable<ProcesoDevolucionBase> procesos,
        ISesionUsuario sesion, IReloj reloj, ProcesadorOutbox procesador, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _pedidos = pedidos; _pagos = pagos; _productos = productos; _movimientos = movimientos;
        _devoluciones = devoluciones; _outbox = outbox; _uow = uow; _reembolso = reembolso;
        _procesos = procesos.ToList(); _sesion = sesion; _reloj = reloj; _procesador = procesador; _auditoria = auditoria;
    }

    public async Task<Resultado<decimal>> ProcesarAsync(Guid pedidoId, MotivoDevolucion motivo, bool productoSinUso, string observacion = "")
    {
        try
        {
            await _aut.ExigirAsync(Permiso.DevolverPedido);
            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return Resultado<decimal>.Fallo("Pedido no encontrado.");
            var proceso = _procesos.FirstOrDefault(p => p.Motivo == motivo)
                          ?? throw new ReglaNegocioException($"No hay proceso para el motivo {motivo}.");
            var ahora = _reloj.Ahora;
            var usuario = _sesion.Actual?.Nombre ?? "sistema";

            var reembolso = await _uow.EjecutarEnTransaccionAsync(async () =>
            {
                var res = proceso.Procesar(pedido, new SolicitudDevolucion(motivo, productoSinUso, ahora, observacion));
                var pago = await _pagos.ObtenerPorPedidoAsync(pedido.Id)
                           ?? throw new ReglaNegocioException("El pedido no tiene un pago asociado.");
                var productos = await _productos.ObtenerPorSkusAsync(res.ReintegroStock.Keys);
                foreach (var p in productos)
                {
                    p.ReintegrarStock(res.ReintegroStock[p.Sku]);   // reintegro UNA sola vez
                    await _movimientos.AgregarAsync(new MovimientoInventario(p.Sku, res.ReintegroStock[p.Sku], "DEVOLUCION", pedido.Numero, ahora, usuario));
                }
                var rmb = await _reembolso.ReembolsarAsync(res.Reembolso, pago.Referencia);
                if (!rmb.Aprobado) throw new ReglaNegocioException($"Reembolso rechazado: {rmb.Mensaje}");
                res.Devolucion.AsignarReferenciaReembolso(rmb.Referencia);
                pago.RegistrarReembolso(res.Reembolso, rmb.Referencia);
                await _devoluciones.AgregarAsync(res.Devolucion);
                var evento = new DevolucionAceptadaEvento
                {
                    PedidoId = pedido.Id, Numero = pedido.Numero, Cliente = pedido.Cliente?.Nombre ?? "",
                    Contacto = OutboxEventos.Contacto(pedido.Cliente), Reembolso = res.Reembolso
                };
                await _outbox.AgregarAsync(OutboxEventos.Crear(evento, ahora));
                await _uow.GuardarCambiosAsync();
                return res.Reembolso;
            });
            await _procesador.ProcesarSinFallarAsync();
            return Resultado<decimal>.Ok(reembolso, $"Devolución aceptada. Reembolso simulado: USD {Dinero.Formato(reembolso)} (sin tarifa de envío).");
        }
        catch (AccesoDenegadoException ex) { return Resultado<decimal>.Fallo(ex.Message); }
        catch (ReglaNegocioException ex)
        {
            await _auditoria.RegistrarAsync("NEGOCIO", "DEVOLUCION_RECHAZADA", ex.Message);
            return Resultado<decimal>.Fallo(ex.Message);
        }
        catch (Exception ex) when (ex is ConcurrenciaException or DuplicadoException)
        {
            await _auditoria.RegistrarAsync("NEGOCIO", "DEVOLUCION_RECHAZADA", "Solicitud duplicada o concurrente.");
            return Resultado<decimal>.Fallo("La devolución ya fue registrada o el pedido cambió. No se aplicó ningún efecto.");
        }
    }
}
