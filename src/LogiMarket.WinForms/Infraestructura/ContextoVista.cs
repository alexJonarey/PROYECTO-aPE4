// ROL: agrupa las dependencias comunes de todas las vistas (ejecutor, mediador, autorizador, sesión)
// para evitar constructores enormes (menos acoplamiento visible, DRY).
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;

namespace LogiMarket.WinForms.Infraestructura;

public sealed class ContextoVista
{
    public ContextoVista(EjecutorOperaciones ejecutor, IMediador mediador, IAutorizador autorizador, ISesionUsuario sesion)
    {
        Ejecutor = ejecutor; Mediador = mediador; Autorizador = autorizador; Sesion = sesion;
    }

    public EjecutorOperaciones Ejecutor { get; }
    public IMediador Mediador { get; }
    public IAutorizador Autorizador { get; }
    public ISesionUsuario Sesion { get; }
}
