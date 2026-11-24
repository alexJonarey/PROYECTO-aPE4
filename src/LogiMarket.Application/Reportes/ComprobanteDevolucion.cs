// PATRÓN: Bridge — ABSTRACCIÓN REFINADA #2: comprobante interno de devolución.
using System.Text;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Reportes;

public sealed class ComprobanteDevolucion : Comprobante
{
    private readonly Pedido _pedido;
    private readonly Devolucion _devolucion;

    public ComprobanteDevolucion(Pedido pedido, Devolucion devolucion, ISalidaDocumento salida) : base(salida)
    {
        _pedido = pedido; _devolucion = devolucion;
    }

    protected override string Titulo => $"Comprobante de devolución {_pedido.Numero}";

    protected override string ConstruirContenido()
    {
        var sb = new StringBuilder();
        sb.AppendLine("COMPROBANTE INTERNO DE DEVOLUCIÓN (demostración, sin validez tributaria)");
        sb.AppendLine($"Pedido: {_pedido.Numero}   Cliente: {_pedido.Cliente?.Nombre}");
        sb.AppendLine($"Motivo: {_devolucion.Motivo}   Fecha: {_devolucion.Fecha:yyyy-MM-dd}");
        sb.AppendLine($"Reembolso simulado: USD {Dinero.Formato(_devolucion.MontoReembolso)} (no incluye tarifa de envío)");
        sb.AppendLine($"Referencia: {_devolucion.ReferenciaReembolso}");
        return sb.ToString();
    }
}
