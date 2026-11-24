// PATRÓN: Bridge — ABSTRACCIÓN REFINADA #1: comprobante interno de venta (NO es factura tributaria).
using System.Text;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Reportes;

public sealed class ComprobanteVenta : Comprobante
{
    private readonly Pedido _pedido;
    private readonly Pago? _pago;

    public ComprobanteVenta(Pedido pedido, Pago? pago, ISalidaDocumento salida) : base(salida)
    {
        _pedido = pedido; _pago = pago;
    }

    protected override string Titulo => $"Comprobante de venta {_pedido.Numero}";

    protected override string ConstruirContenido()
    {
        var sb = new StringBuilder();
        sb.AppendLine("COMPROBANTE INTERNO DE VENTA (demostración, sin validez tributaria)");
        sb.AppendLine($"Pedido: {_pedido.Numero}   Estado: {_pedido.Estado}");
        sb.AppendLine($"Cliente: {_pedido.Cliente?.Nombre}");
        sb.AppendLine(new string('-', 52));
        foreach (var l in _pedido.Lineas)
            sb.AppendLine($"{l.Sku,-14} x{l.Cantidad,-3} {Dinero.Formato(l.PrecioUnitario),8} = {Dinero.Formato(l.Subtotal),9}");
        sb.AppendLine(new string('-', 52));
        sb.AppendLine($"Subtotal : {Dinero.Formato(_pedido.Subtotal)}");
        sb.AppendLine($"Descuento: {Dinero.Formato(_pedido.Descuento)} ({_pedido.PoliticaDescuento})");
        sb.AppendLine($"Tarifa   : {Dinero.Formato(_pedido.Tarifa)} ({_pedido.Entrega})");
        sb.AppendLine($"TOTAL    : {Dinero.Formato(_pedido.Total)}");
        sb.AppendLine($"Pago     : {(_pago is null ? "pendiente" : $"{_pago.Referencia} ({_pago.Proveedor})")}");
        return sb.ToString();
    }
}
