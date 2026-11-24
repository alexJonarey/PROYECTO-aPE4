// PATRÓN: Prototype — prototipo anidado. Clonar() es PROFUNDO: copia también la lista de
// subcomponentes (estructura anidada de kits) para que copia y original no compartan referencias.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Borrador;

public sealed class LineaBorrador : IPrototipo<LineaBorrador>
{
    private readonly List<LineaBorrador> _sub = new();

    public LineaBorrador(string sku, string nombre, int cantidad, bool esKit, IEnumerable<LineaBorrador>? subcomponentes = null)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad debe ser mayor que cero.");
        Sku = sku; Nombre = nombre; Cantidad = cantidad; EsKit = esKit;
        if (subcomponentes != null) _sub.AddRange(subcomponentes.Select(s => s.Clonar()));
    }

    public string Sku { get; }
    public string Nombre { get; }
    public bool EsKit { get; }
    public int Cantidad { get; private set; }
    public IReadOnlyList<LineaBorrador> Subcomponentes => _sub;

    public void CambiarCantidad(int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad debe ser mayor que cero.");
        Cantidad = cantidad;
    }

    public LineaBorrador Clonar() => new(Sku, Nombre, Cantidad, EsKit, _sub);
}
