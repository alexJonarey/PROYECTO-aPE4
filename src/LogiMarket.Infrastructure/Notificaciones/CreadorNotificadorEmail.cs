// PATRÓN: Factory Method — CREADOR CONCRETO de correo: implementa el método de fábrica y entrega un
// NotificadorEmail. Es de los pocos lugares donde existe "new NotificadorEmail" (nunca en WinForms).
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Notificaciones;

public sealed class CreadorNotificadorEmail : CreadorNotificador
{
    private readonly IRegistroNotificaciones _registro;
    private readonly ConfiguracionDemostracion _config;

    public CreadorNotificadorEmail(IRegistroNotificaciones registro, ConfiguracionDemostracion config)
    {
        _registro = registro; _config = config;
    }

    public override MedioNotificacion Medio => MedioNotificacion.Email;
    protected override INotificador CrearNotificador() => new NotificadorEmail(_registro, _config);
}
