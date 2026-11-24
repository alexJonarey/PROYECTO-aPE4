// PATRÓN: Factory Method — CREADOR CONCRETO de SMS (segunda variante).
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Notificaciones;

public sealed class CreadorNotificadorSms : CreadorNotificador
{
    private readonly IRegistroNotificaciones _registro;
    private readonly ConfiguracionDemostracion _config;

    public CreadorNotificadorSms(IRegistroNotificaciones registro, ConfiguracionDemostracion config)
    {
        _registro = registro; _config = config;
    }

    public override MedioNotificacion Medio => MedioNotificacion.Sms;
    protected override INotificador CrearNotificador() => new NotificadorSms(_registro, _config);
}
