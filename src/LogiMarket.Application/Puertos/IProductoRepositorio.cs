// PATRÓN: Repository (arquitectura) — puerto. Application depende de la interfaz; EF Core queda en Infrastructure.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IProductoRepositorio
{
    Task<Producto?> ObtenerPorSkuAsync(string sku);
    Task<IReadOnlyList<Producto>> ListarAsync(string? filtro = null);
    Task<IReadOnlyList<Producto>> ObtenerPorSkusAsync(IEnumerable<string> skus);
    Task AgregarAsync(Producto producto);
    void Eliminar(Producto producto);
}
