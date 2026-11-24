// PATRÓN: Command — comando concreto "DespacharPedido". Receptor: DespacharPedidoServicio.
using LogiMarket.Application.Common;

namespace LogiMarket.Application.Comandos;

public sealed class DespacharPedidoCommand : IComandoPedido
{
    private readonly DespacharPedidoServicio _servicio;
    private readonly Guid _pedidoId;

    public DespacharPedidoCommand(DespacharPedidoServicio servicio, Guid pedidoId)
    {
        _servicio = servicio; _pedidoId = pedidoId;
    }

    public string Nombre => "DespacharPedido";
    public string Entrada => $"pedido={_pedidoId:N}";
    public async Task<Resultado> EjecutarAsync() => await _servicio.DespacharAsync(_pedidoId);
}
