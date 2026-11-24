// PATRÓN: Repository — puerto de pagos (consulta por clave de idempotencia para evitar cobros dobles).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IPagoRepositorio
{
    Task<Pago?> ObtenerPorClaveAsync(string claveIdempotencia);
    Task<Pago?> ObtenerPorPedidoAsync(Guid pedidoId);
    Task<IReadOnlyList<Pago>> ListarAsync();
    Task AgregarAsync(Pago pago);
}
