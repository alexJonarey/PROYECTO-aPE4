// PATRÓN: Factory Method — PRODUCTO CONCRETO #2 (SMS simulado). Trunca el mensaje a 160 caracteres.
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Notificaciones;

public sealed class NotificadorSms : INotificador
{
    private readonly IRegistroNotificaciones _registro;
    private readonly ConfiguracionDemostracion _config;

    public NotificadorSms(IRegistroNotificaciones registro, ConfiguracionDemostracion config)
    {
        _registro = registro; _config = config;
    }

    public MedioNotificacion Medio => MedioNotificacion.Sms;

    public Task EnviarAsync(AvisoNotificacion aviso)
    {
        if (_config.ForzarFalloOutbox) throw new InvalidOperationException("Fallo simulado del notificador SMS.");
        var texto = aviso.Mensaje.Length > 160 ? aviso.Mensaje[..160] : aviso.Mensaje;
        _registro.Registrar(Medio, aviso.Destinatario, aviso.Asunto, texto);
        return Task.CompletedTask;
    }
}
