// PATRÓN: State — estado VALIDADO: puede cobrarse o cancelarse; ya no se edita.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoValidado : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Validado;
    public override EstadoPedido Pagar() => EstadoPedido.Pagado;
    public override EstadoPedido Cancelar() => EstadoPedido.Cancelado;
}
