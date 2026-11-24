// PATRÓN: Repository — puerto del kardex de inventario.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IMovimientoRepositorio
{
    Task AgregarAsync(MovimientoInventario movimiento);
    Task<IReadOnlyList<MovimientoInventario>> ListarAsync(string? sku = null, int maximo = 500);
}
