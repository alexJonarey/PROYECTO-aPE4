// PATRÓN: State (comportamental) — contrato del estado.
// POR QUÉ: cada estado del pedido define qué acciones acepta o rechaza. Evita un switch gigante y
// hace que agregar un estado no obligue a editar las reglas de los demás.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos.Estados;

public interface IEstadoPedido
{
    EstadoPedido Estado { get; }
    bool PermiteEditar { get; }
    EstadoPedido Validar();
    EstadoPedido Pagar();
    EstadoPedido Despachar();
    EstadoPedido Entregar();
    EstadoPedido Cancelar();
}
