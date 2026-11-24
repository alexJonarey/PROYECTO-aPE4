// PATRÓN: Repository — puerto de kits (incluye sus componentes).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IKitRepositorio
{
    Task<IReadOnlyList<Kit>> ListarAsync();
    Task<Kit?> ObtenerPorSkuAsync(string sku);
    Task AgregarAsync(Kit kit);
    void Eliminar(Kit kit);
}
