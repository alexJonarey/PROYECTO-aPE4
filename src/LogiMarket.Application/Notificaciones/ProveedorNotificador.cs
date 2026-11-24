// ROL: selecciona el creador según el medio configurado. La selección sucede FUERA de los formularios;
// añadir un tercer medio es registrar otro CreadorNotificador (OCP).
using LogiMarket.Application.Configuracion;
using LogiMarket.Domain.Common;

namespace LogiMarket.Application.Notificaciones;

public sealed class ProveedorNotificador
{
    private readonly Dictionary<MedioNotificacion, CreadorNotificador> _creadores;
    private readonly ConfiguracionDemostracion _config;

    public ProveedorNotificador(IEnumerable<CreadorNotificador> creadores, ConfiguracionDemostracion config)
    {
        _creadores = creadores.ToDictionary(c => c.Medio);
        _config = config;
    }

    public CreadorNotificador Obtener() => Obtener(_config.Medio);

    public CreadorNotificador Obtener(MedioNotificacion medio) =>
        _creadores.TryGetValue(medio, out var c) ? c : throw new ReglaNegocioException($"No hay creador para {medio}.");
}
