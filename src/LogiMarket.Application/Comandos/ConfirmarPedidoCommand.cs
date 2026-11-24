// PATRÓN: Command — comando concreto "ConfirmarPedido". Receptor: ConfirmacionPedidoFacade.
using LogiMarket.Application.Common;

namespace LogiMarket.Application.Comandos;

public sealed class ConfirmarPedidoCommand : IComandoPedido
{
    private readonly ConfirmacionPedidoFacade _facade;
    private readonly Guid _pedidoId;
    private readonly string _clave;

    public ConfirmarPedidoCommand(ConfirmacionPedidoFacade facade, Guid pedidoId, string claveIdempotencia)
    {
        _facade = facade; _pedidoId = pedidoId; _clave = claveIdempotencia;
    }

    public string Nombre => "ConfirmarPedido";
    public string Entrada => $"pedido={_pedidoId:N} clave={_clave}";
    public async Task<Resultado> EjecutarAsync() => await _facade.ConfirmarAsync(_pedidoId, _clave);
}
