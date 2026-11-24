// ROL: kardex. Cada cambio de stock deja un movimiento (+/-) con motivo y referencia para trazabilidad.
namespace LogiMarket.Domain.Entities;

public class MovimientoInventario
{
    public Guid Id { get; private set; }
    public string Sku { get; private set; } = "";
    public int Cantidad { get; private set; }
    public string Motivo { get; private set; } = "";
    public string Referencia { get; private set; } = "";
    public DateTime Fecha { get; private set; }
    public string Usuario { get; private set; } = "";

    private MovimientoInventario() { }

    public MovimientoInventario(string sku, int cantidad, string motivo, string referencia, DateTime fecha, string usuario)
    {
        Id = Guid.NewGuid();
        Sku = sku;
        Cantidad = cantidad;
        Motivo = motivo;
        Referencia = referencia;
        Fecha = fecha;
        Usuario = usuario;
    }
}
