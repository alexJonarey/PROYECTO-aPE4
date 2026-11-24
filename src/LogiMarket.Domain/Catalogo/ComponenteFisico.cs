// ROL: objeto de valor que devuelve el Iterator: un SKU final con su cantidad ya multiplicada
// por todos los niveles de anidamiento del kit.
namespace LogiMarket.Domain.Catalogo;

public sealed record ComponenteFisico(string Sku, string Nombre, int Cantidad, decimal PrecioUnitario, decimal Peso);
