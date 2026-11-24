// ROL: puerto de la sesión actual (quién está operando y con qué rol).
namespace LogiMarket.Application.Seguridad;

public interface ISesionUsuario
{
    UsuarioSesion? Actual { get; }
    bool EstaAutenticado { get; }
    void Iniciar(UsuarioSesion usuario);
    void Cerrar();
}
