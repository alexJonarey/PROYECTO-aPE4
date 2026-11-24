// PATRÓN: Flyweight (estructural) — estado INTRÍNSECO e inmutable (nombre, categoría, descripción).
// Se comparte entre todas las filas de vista del mismo SKU.
namespace LogiMarket.Application.Catalogo;

public sealed record MetadatosSku(string Sku, string Nombre, string Categoria, string Descripcion);
