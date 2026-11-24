// ROL: receptor del comando CancelarPedido (lado "comando" de CQRS). La regla "solo BORRADOR o VALIDADO"
// la impone el State del dominio; aquí solo se autoriza, se guarda y se audita.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;

namespace LogiMarket.Application.Comandos;

public sealed class CancelarPedidoServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IUnitOfWork _uow;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly IRegistradorAuditoria _auditoria;

    public CancelarPedidoServicio(IAutorizador aut, IPedidoRepositorio pedidos, IUnitOfWork uow, ISesionUsuario sesion,
                                  IReloj reloj, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _pedidos = pedidos; _uow = uow; _sesion = sesion; _reloj = reloj; _auditoria = auditoria;
    }

    public async Task<Resultado> CancelarAsync(Guid pedidoId)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.CancelarPedido);
            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return Resultado.Fallo("Pedido no encontrado.");
            pedido.Cancelar(_reloj.Ahora, _sesion.Actual?.Nombre ?? "sistema");
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PEDIDO_CANCELADO", pedido.Numero);
            return Resultado.Ok($"Pedido {pedido.Numero} cancelado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex)
        {
            await _auditoria.RegistrarAsync("NEGOCIO", "CANCELACION_RECHAZADA", ex.Message);
            return Resultado.Fallo(ex.Message);
        }
        catch (ConcurrenciaException) { return Resultado.Fallo("El pedido cambió durante la operación. Reintente."); }
    }
}
