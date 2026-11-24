// ROL: interruptores de la pantalla de demostración (proveedor de pago, fallo de cobro, fallo de Outbox,
// medio de notificación). SOLO afectan a las pasarelas/notificadores SIMULADOS; no alteran las reglas
// de negocio ni falsean resultados. Registrado como singleton.
using LogiMarket.Application.Notificaciones;

namespace LogiMarket.Application.Configuracion;

public sealed class ConfiguracionDemostracion
{
    public volatile bool ForzarFalloCobro;
    public volatile bool ForzarFalloOutbox;
    public ProveedorPagoDemo Proveedor { get; set; } = ProveedorPagoDemo.Legado;
    public MedioNotificacion Medio { get; set; } = MedioNotificacion.Email;
}
