// ROL: puerto de autorización usado por todos los casos de uso (ISP: solo dos operaciones).
namespace LogiMarket.Application.Seguridad;

public interface IAutorizador
{
    bool Puede(Permiso permiso);
    Task ExigirAsync(Permiso permiso);
}
