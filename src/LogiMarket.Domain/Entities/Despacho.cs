// ROL: despacho con guía simulada. La etiqueta la construye la familia de la Abstract Factory (ESTÁNDAR/EXPRÉS).
namespace LogiMarket.Domain.Entities;

public class Despacho
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string Guia { get; private set; } = "";
    public string Servicio { get; private set; } = "";
    public string Etiqueta { get; private set; } = "";
    public DateTime FechaDespacho { get; private set; }
    public DateTime FechaEstimada { get; private set; }
    public DateTime? FechaEntrega { get; private set; }

    private Despacho() { }

    public Despacho(Guid pedidoId, string guia, string servicio, string etiqueta, DateTime fechaDespacho, DateTime fechaEstimada)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        Guia = guia;
        Servicio = servicio;
        Etiqueta = etiqueta;
        FechaDespacho = fechaDespacho;
        FechaEstimada = fechaEstimada;
    }

    public void RegistrarEntrega(DateTime fecha) => FechaEntrega = fecha;
}
