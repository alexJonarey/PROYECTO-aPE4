// ROL: puerto de la bandeja de salida de notificaciones simuladas (correo/SMS). Permite comprobar
// qué colaborador concreto emitió cada aviso.
using LogiMarket.Application.Notificaciones;

namespace LogiMarket.Application.Puertos;

public interface IRegistroNotificaciones
{
    void Registrar(MedioNotificacion medio, string destinatario, string asunto, string mensaje);
    IReadOnlyList<RegistroNotificacion> Obtener();
}
