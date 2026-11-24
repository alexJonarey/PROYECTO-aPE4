// PATRÓN: Repository — puerto del agregado Pedido (carga líneas, componentes, cliente e historial).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IPedidoRepositorio
{
    Task<Pedido?> ObtenerAsync(Guid id);
    Task<IReadOnlyList<Pedido>> ListarAsync();
    Task AgregarAsync(Pedido pedido);
}
