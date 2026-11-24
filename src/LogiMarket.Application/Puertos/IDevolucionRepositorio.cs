// PATRÓN: Repository — puerto de devoluciones (única por pedido).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IDevolucionRepositorio
{
    Task AgregarAsync(Devolucion devolucion);
    Task<Devolucion?> ObtenerPorPedidoAsync(Guid pedidoId);
}
