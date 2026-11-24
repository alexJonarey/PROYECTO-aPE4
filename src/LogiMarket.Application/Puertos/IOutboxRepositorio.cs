// PATRÓN: Repository — puerto de la tabla Outbox (eventos pendientes de procesar).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IOutboxRepositorio
{
    Task AgregarAsync(EventoOutbox evento);
    Task<IReadOnlyList<EventoOutbox>> ObtenerPendientesAsync(int maximo);
    Task<int> ContarPendientesAsync();
}
