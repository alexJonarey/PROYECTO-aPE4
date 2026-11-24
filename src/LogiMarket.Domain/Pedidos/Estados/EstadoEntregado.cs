// PATRÓN: State — estado ENTREGADO (final): sin transiciones; la devolución es una operación aparte.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoEntregado : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Entregado;
}
