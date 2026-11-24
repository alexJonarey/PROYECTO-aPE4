// PATRÓN: Factory Method (creacional) — PRODUCTO. Contrato común de todos los notificadores (EMAIL, SMS...).
namespace LogiMarket.Application.Notificaciones;

public interface INotificador
{
    MedioNotificacion Medio { get; }
    Task EnviarAsync(AvisoNotificacion aviso);
}
