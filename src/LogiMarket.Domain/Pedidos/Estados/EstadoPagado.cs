// PATRÓN: State — estado PAGADO: solo puede despacharse. NO se cancela ni se edita (regla de negocio).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoPagado : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Pagado;
    public override EstadoPedido Despachar() => EstadoPedido.Despachado;
}
