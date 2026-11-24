// ROL: historial de cambios de estado de un pedido (trazabilidad exigida por el caso).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entities;

public class PedidoHistorial
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public EstadoPedido? EstadoAnterior { get; private set; }
    public EstadoPedido EstadoNuevo { get; private set; }
    public DateTime Fecha { get; private set; }
    public string Usuario { get; private set; } = "";

    private PedidoHistorial() { }

    internal PedidoHistorial(Guid pedidoId, EstadoPedido? anterior, EstadoPedido nuevo, DateTime fecha, string usuario)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        EstadoAnterior = anterior;
        EstadoNuevo = nuevo;
        Fecha = fecha;
        Usuario = usuario;
    }
}
