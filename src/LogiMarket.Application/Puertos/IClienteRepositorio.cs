// PATRÓN: Repository — puerto de clientes.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IClienteRepositorio
{
    Task<Cliente?> ObtenerAsync(Guid id);
    Task<IReadOnlyList<Cliente>> ListarAsync(string? filtro = null);
    Task AgregarAsync(Cliente cliente);
}
