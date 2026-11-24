// ROL: caso de uso de entrega (BODEGA/ADMIN). DESPACHADO -> ENTREGADO por State; guarda la fecha de entrega
// del despacho (necesaria para calcular los plazos de devolución).
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;

namespace LogiMarket.Application.Comandos;

public sealed class EntregarPedidoServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IDespachoRepositorio _despachos;
    private readonly IUnitOfWork _uow;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly IRegistradorAuditoria _auditoria;

    public EntregarPedidoServicio(IAutorizador aut, IPedidoRepositorio pedidos, IDespachoRepositorio despachos,
        IUnitOfWork uow, ISesionUsuario sesion, IReloj reloj, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _pedidos = pedidos; _despachos = despachos; _uow = uow; _sesion = sesion; _reloj = reloj; _auditoria = auditoria;
    }

    public async Task<Resultado> EntregarAsync(Guid pedidoId)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.EntregarPedido);
            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return Resultado.Fallo("Pedido no encontrado.");
            var ahora = _reloj.Ahora;
            pedido.Entregar(ahora, _sesion.Actual?.Nombre ?? "sistema");
            (await _despachos.ObtenerPorPedidoAsync(pedido.Id))?.RegistrarEntrega(ahora);
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PEDIDO_ENTREGADO", pedido.Numero);
            return Resultado.Ok($"Pedido {pedido.Numero} entregado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex)
        {
            await _auditoria.RegistrarAsync("NEGOCIO", "ENTREGA_RECHAZADA", ex.Message);
            return Resultado.Fallo(ex.Message);
        }
        catch (ConcurrenciaException) { return Resultado.Fallo("El pedido cambió durante la operación. Reintente."); }
    }
}
