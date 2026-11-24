// PATRÓN: Composite — COMPUESTO.
// POR QUÉ: un kit contiene productos u otros kits; Precio y Peso se calculan de forma recursiva
// (KIT_TELETRABAJO = KIT_OFICINA + P03 = 60.00). Agregar() rechaza referencias circulares.
using LogiMarket.Domain.Catalogo.Iteracion;
using LogiMarket.Domain.Catalogo.Visitantes;
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Catalogo;

public sealed class KitCompuesto : IElementoCatalogo
{
    private readonly List<ComponenteKit> _hijos = new();

    public KitCompuesto(string sku, string nombre, string descripcion)
    {
        Sku = sku; Nombre = nombre; Descripcion = descripcion;
    }

    public string Sku { get; }
    public string Nombre { get; }
    public string Categoria => "Kit";
    public string Descripcion { get; }
    public bool EsKit => true;
    public IReadOnlyList<ComponenteKit> Componentes => _hijos;

    public decimal Precio => Dinero.Redondear(_hijos.Sum(h => h.Elemento.Precio * h.Cantidad));
    public decimal Peso => _hijos.Sum(h => h.Elemento.Peso * h.Cantidad);

    public void Agregar(IElementoCatalogo elemento, int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad de un componente debe ser positiva.");
        if (ReferenceEquals(elemento, this) || elemento.Contiene(this))
            throw new ReglaNegocioException($"Referencia circular: el kit {Sku} no puede contenerse a sí mismo (directa o indirectamente).");
        _hijos.Add(new ComponenteKit(elemento, cantidad));
    }

    public bool Contiene(IElementoCatalogo otro) =>
        _hijos.Any(h => ReferenceEquals(h.Elemento, otro) || h.Elemento.Contiene(otro));

    public void Aceptar(IVisitanteCatalogo visitante) => visitante.VisitarKit(this);
    public IIteradorComponentes CrearIterador() => new IteradorComponentesFisicos(this);
}
