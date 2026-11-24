// PATRÓN: State — estado CANCELADO (final): rechaza cualquier acción.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoCancelado : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Cancelado;
}
