// ROL: receptor del comando DespacharPedido. Usa la Abstract Factory (familia ESTÁNDAR/EXPRÉS) para plazo y
// etiqueta, y guarda despacho + evento Outbox en una transacción. El State impide despachar antes de pagar.
using LogiMarket.Application.Common;
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Entrega;

namespace LogiMarket.Application.Comandos;

public sealed class DespacharPedidoServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IDespachoRepositorio _despachos;
    private readonly IOutboxRepositorio _outbox;
    private readonly RegistroFabricasEntrega _fabricas;
    private readonly IUnitOfWork _uow;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly ProcesadorOutbox _procesador;
    private readonly IRegistradorAuditoria _auditoria;

    public DespacharPedidoServicio(IAutorizador aut, IPedidoRepositorio pedidos, IDespachoRepositorio despachos,
        IOutboxRepositorio outbox, RegistroFabricasEntrega fabricas, IUnitOfWork uow, ISesionUsuario sesion,
        IReloj reloj, ProcesadorOutbox procesador, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _pedidos = pedidos; _despachos = despachos; _outbox = outbox; _fabricas = fabricas;
        _uow = uow; _sesion = sesion; _reloj = reloj; _procesador = procesador; _auditoria = auditoria;
    }

    public async Task<Resultado<string>> DespacharAsync(Guid pedidoId)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.DespacharPedido);
            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return Resultado<string>.Fallo("Pedido no encontrado.");
            var ahora = _reloj.Ahora;
            var usuario = _sesion.Actual?.Nombre ?? "sistema";

            var guia = await _uow.EjecutarEnTransaccionAsync(async () =>
            {
                pedido.Despachar(ahora, usuario);   // State: rechaza si no está PAGADO
                var fabrica = _fabricas.Obtener(pedido.Entrega);
                var numeroGuia = $"GUIA-{ahora:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
                var estimada = fabrica.CrearCalculadorPlazo().Estimar(ahora);
                var etiqueta = fabrica.CrearConstructorEtiqueta().Construir(numeroGuia, pedido.Cliente!.Nombre, estimada);
                await _despachos.AgregarAsync(new Despacho(pedido.Id, numeroGuia, fabrica.Tipo.ToString().ToUpperInvariant(), etiqueta, ahora, estimada));
                var evento = new DespachoRegistradoEvento
                {
                    PedidoId = pedido.Id, Numero = pedido.Numero, Cliente = pedido.Cliente.Nombre,
                    Contacto = OutboxEventos.Contacto(pedido.Cliente), Guia = numeroGuia
                };
                await _outbox.AgregarAsync(OutboxEventos.Crear(evento, ahora));
                await _uow.GuardarCambiosAsync();
                return numeroGuia;
            });
            await _procesador.ProcesarSinFallarAsync();
            return Resultado<string>.Ok(guia, $"Pedido {pedido.Numero} despachado. Guía {guia}.");
        }
        catch (AccesoDenegadoException ex) { return Resultado<string>.Fallo(ex.Message); }
        catch (ReglaNegocioException ex)
        {
            await _auditoria.RegistrarAsync("NEGOCIO", "DESPACHO_RECHAZADO", ex.Message);
            return Resultado<string>.Fallo(ex.Message);
        }
        catch (ConcurrenciaException) { return Resultado<string>.Fallo("El pedido cambió durante la operación. Reintente."); }
    }
}
