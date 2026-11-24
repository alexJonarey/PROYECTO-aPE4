// ROL: sesión en memoria. Se registra como SINGLETON en DI (una sesión por aplicación local).
namespace LogiMarket.Application.Seguridad;

public sealed class SesionUsuario : ISesionUsuario
{
    private volatile UsuarioSesion? _actual;

    public UsuarioSesion? Actual => _actual;
    public bool EstaAutenticado => _actual is not null;
    public void Iniciar(UsuarioSesion usuario) => _actual = usuario;
    public void Cerrar() => _actual = null;
}
