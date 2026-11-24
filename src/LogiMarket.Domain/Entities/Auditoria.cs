// ROL: bitácora de auditoría (negocio, pagos y seguridad). Se escribe en una conexión independiente
// para que un intento denegado o un rollback no borre la evidencia.
namespace LogiMarket.Domain.Entities;

public class Auditoria
{
    public Guid Id { get; private set; }
    public DateTime Fecha { get; private set; }
    public string Usuario { get; private set; } = "";
    public string Tipo { get; private set; } = "";
    public string Accion { get; private set; } = "";
    public string Detalle { get; private set; } = "";
    public string? Correlacion { get; private set; }

    private Auditoria() { }

    public Auditoria(DateTime fecha, string usuario, string tipo, string accion, string detalle, string? correlacion)
    {
        Id = Guid.NewGuid();
        Fecha = fecha;
        Usuario = usuario;
        Tipo = tipo;
        Accion = accion;
        Detalle = detalle;
        Correlacion = correlacion;
    }
}
