// ROL: objeto de valor con los importes del pedido. Fórmula oficial:
// total = subtotal - descuento + tarifa (decimal, redondeo AwayFromZero, sin IVA).
namespace LogiMarket.Domain.Pedidos;

public sealed record Cotizacion(decimal Subtotal, decimal Descuento, string PoliticaDescuento, decimal Tarifa, decimal Total, int UnidadesFisicas);
