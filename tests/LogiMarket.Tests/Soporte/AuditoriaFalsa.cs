// ROL: doble de prueba del puerto de auditoría: guarda las acciones en orden para verificar el Decorator.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Tests.Soporte;

public sealed class AuditoriaFalsa : IRegistradorAuditoria
{
    public List<string> Acciones { get; } = new();

    public Task RegistrarAsync(string tipo, string accion, string detalle, string? correlacion = null)
    {
        Acciones.Add(accion);
        return Task.CompletedTask;
    }
}
