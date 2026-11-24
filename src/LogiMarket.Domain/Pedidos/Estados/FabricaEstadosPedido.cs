// ROL: obtiene el objeto State que corresponde al valor persistido (enum). Los estados no tienen datos,
// por lo que se comparten como instancias únicas (ligero, sin asignaciones por llamada).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public static class FabricaEstadosPedido
{
    private static readonly Dictionary<EstadoPedido, IEstadoPedido> Estados = new()
    {
        [EstadoPedido.Borrador] = new EstadoBorrador(),
        [EstadoPedido.Validado] = new EstadoValidado(),
        [EstadoPedido.Pagado] = new EstadoPagado(),
        [EstadoPedido.Despachado] = new EstadoDespachado(),
        [EstadoPedido.Entregado] = new EstadoEntregado(),
        [EstadoPedido.Cancelado] = new EstadoCancelado()
    };

    public static IEstadoPedido Para(EstadoPedido estado) => Estados[estado];
}
