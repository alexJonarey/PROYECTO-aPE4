// PATRÓN: Factory Method — PRODUCTO CONCRETO #1 (correo simulado). Escribe en la bandeja de salida
// (colaborador real). Con "fallo de Outbox" activo lanza excepción para probar la recuperación.
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Notificaciones;

public sealed class NotificadorEmail : INotificador
{
    private readonly IRegistroNotificaciones _registro;
    private readonly ConfiguracionDemostracion _config;

    public NotificadorEmail(IRegistroNotificaciones registro, ConfiguracionDemostracion config)
    {
        _registro = registro; _config = config;
    }

    public MedioNotificacion Medio => MedioNotificacion.Email;

    public Task EnviarAsync(AvisoNotificacion aviso)
    {
        if (_config.ForzarFalloOutbox) throw new InvalidOperationException("Fallo simulado del notificador de correo.");
        _registro.Registrar(Medio, aviso.Destinatario, aviso.Asunto, aviso.Mensaje);
        return Task.CompletedTask;
    }
}
