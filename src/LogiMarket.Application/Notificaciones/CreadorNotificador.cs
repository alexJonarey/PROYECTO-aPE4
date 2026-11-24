// PATRÓN: Factory Method (creacional) — CREADOR abstracto.
// POR QUÉ: NotificarAsync() usa el método de fábrica CrearNotificador() que cada creador concreto
// implementa. El resto del sistema (formularios, observadores) nunca hace "new" de un notificador concreto.
namespace LogiMarket.Application.Notificaciones;

public abstract class CreadorNotificador
{
    public abstract MedioNotificacion Medio { get; }

    protected abstract INotificador CrearNotificador();   // <- el método de fábrica

    public async Task NotificarAsync(AvisoNotificacion aviso)
    {
        var notificador = CrearNotificador();
        await notificador.EnviarAsync(aviso);
    }
}
