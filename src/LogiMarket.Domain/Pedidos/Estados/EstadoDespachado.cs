// PATRÓN: State — estado DESPACHADO: solo puede entregarse.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoDespachado : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Despachado;
    public override EstadoPedido Entregar() => EstadoPedido.Entregado;
}
