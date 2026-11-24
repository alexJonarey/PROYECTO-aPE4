// ROL: valor persistido del estado del pedido. El COMPORTAMIENTO vive en los objetos State (IEstadoPedido).
namespace LogiMarket.Domain.Enums;

public enum EstadoPedido { Borrador, Validado, Pagado, Despachado, Entregado, Cancelado }
