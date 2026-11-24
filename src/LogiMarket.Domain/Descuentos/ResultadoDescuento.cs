// ROL: resultado de aplicar la política elegida (nombre, tasa y monto ya redondeado).
namespace LogiMarket.Domain.Descuentos;

public sealed record ResultadoDescuento(string Politica, decimal Tasa, decimal Monto);
