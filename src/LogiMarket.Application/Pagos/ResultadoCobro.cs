// ROL: resultado contractual de una pasarela. Todos los proveedores devuelven lo mismo (LSP).
namespace LogiMarket.Application.Pagos;

public sealed record ResultadoCobro(bool Aprobado, string Referencia, string Mensaje, string Proveedor);
