// ROL: mensaje a enviar (destinatario, asunto y cuerpo). Es independiente del medio.
namespace LogiMarket.Application.Notificaciones;

public sealed record AvisoNotificacion(string Destinatario, string Asunto, string Mensaje);
