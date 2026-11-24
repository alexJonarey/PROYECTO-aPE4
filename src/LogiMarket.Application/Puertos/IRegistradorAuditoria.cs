// ROL: puerto de escritura de auditoría. Su implementación usa una conexión INDEPENDIENTE para que
// un intento denegado o un rollback no borre la evidencia (y no bloquee la transacción de negocio).
namespace LogiMarket.Application.Puertos;

public interface IRegistradorAuditoria
{
    Task RegistrarAsync(string tipo, string accion, string detalle, string? correlacion = null);
}
