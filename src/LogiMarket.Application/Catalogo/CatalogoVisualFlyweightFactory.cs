// PATRÓN: Flyweight — FÁBRICA de objetos compartidos.
// POR QUÉ: con 1.000+ filas de grilla, los metadatos de un SKU se crean UNA vez y se reutilizan
// (ReferenceEquals = true). Stock, cantidad y precio de venta son estado EXTRÍNSECO por fila.
using System.Collections.Concurrent;

namespace LogiMarket.Application.Catalogo;

public sealed class CatalogoVisualFlyweightFactory
{
    private readonly ConcurrentDictionary<string, MetadatosSku> _cache = new();

    public int InstanciasCompartidas => _cache.Count;

    public MetadatosSku Obtener(string sku, string nombre, string categoria, string descripcion) =>
        _cache.GetOrAdd(sku, _ => new MetadatosSku(sku, nombre, categoria, descripcion));

    public void Limpiar() => _cache.Clear();
}
