// PATRÓN: Command — comando concreto "CancelarPedido". Receptor: CancelarPedidoServicio.
using LogiMarket.Application.Common;

namespace LogiMarket.Application.Comandos;

public sealed class CancelarPedidoCommand : IComandoPedido
{
    private readonly CancelarPedidoServicio _servicio;
    private readonly Guid _pedidoId;

    public CancelarPedidoCommand(CancelarPedidoServicio servicio, Guid pedidoId)
    {
        _servicio = servicio; _pedidoId = pedidoId;
    }

    public string Nombre => "CancelarPedido";
    public string Entrada => $"pedido={_pedidoId:N}";
    public Task<Resultado> EjecutarAsync() => _servicio.CancelarAsync(_pedidoId);
}
