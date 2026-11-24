// PATRÓN: State — estado BORRADOR: editable; puede validarse o cancelarse.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public sealed class EstadoBorrador : EstadoPedidoBase
{
    public override EstadoPedido Estado => EstadoPedido.Borrador;
    public override bool PermiteEditar => true;
    public override EstadoPedido Validar() => EstadoPedido.Validado;
    public override EstadoPedido Cancelar() => EstadoPedido.Cancelado;
}
