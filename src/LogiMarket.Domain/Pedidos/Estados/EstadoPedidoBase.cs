// PATRÓN: State — base con comportamiento por defecto = RECHAZAR (DRY).
// POR QUÉ: cada estado concreto solo sobrescribe las transiciones que SÍ permite.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public abstract class EstadoPedidoBase : IEstadoPedido
{
    public abstract EstadoPedido Estado { get; }
    public virtual bool PermiteEditar => false;

    public virtual EstadoPedido Validar() => Rechazar("validar");
    public virtual EstadoPedido Pagar() => Rechazar("cobrar");
    public virtual EstadoPedido Despachar() => Rechazar("despachar");
    public virtual EstadoPedido Entregar() => Rechazar("entregar");
    public virtual EstadoPedido Cancelar() => Rechazar("cancelar");

    protected EstadoPedido Rechazar(string accion) =>
        throw new ReglaNegocioException($"No se puede {accion} un pedido en estado {Estado.ToString().ToUpperInvariant()}.");
}
