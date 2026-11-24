// ROL: objeto de valor con una notificación ya enviada (evidencia de la ejecución real del colaborador).
namespace LogiMarket.Application.Notificaciones;

public sealed record RegistroNotificacion(DateTime Fecha, MedioNotificacion Medio, string Destinatario, string Asunto, string Mensaje);
