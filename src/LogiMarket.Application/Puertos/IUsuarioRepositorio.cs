// PATRÓN: Repository — puerto de usuarios locales.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario);
    Task AgregarAsync(Usuario usuario);
}
