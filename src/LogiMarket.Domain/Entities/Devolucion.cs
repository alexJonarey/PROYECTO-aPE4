// ROL: devolución TOTAL. Índice único por PedidoId en BD: una sola devolución por pedido.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entities;

public class Devolucion
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public MotivoDevolucion Motivo { get; private set; }
    public DateTime Fecha { get; private set; }
    public decimal MontoReembolso { get; private set; }
    public string ReferenciaReembolso { get; private set; } = "";
    public string Observacion { get; private set; } = "";

    private Devolucion() { }

    public Devolucion(Guid pedidoId, MotivoDevolucion motivo, DateTime fecha, decimal montoReembolso, string observacion)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        Motivo = motivo;
        Fecha = fecha;
        MontoReembolso = montoReembolso;
        Observacion = observacion;
    }

    public void AsignarReferenciaReembolso(string referencia) => ReferenciaReembolso = referencia;
}
