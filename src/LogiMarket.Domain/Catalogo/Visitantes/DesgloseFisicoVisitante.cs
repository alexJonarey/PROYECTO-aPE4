// PATRÓN: Visitor — visitante concreto #1.
// POR QUÉ: calcula el desglose físico por SKU de un kit (KIT_TELETRABAJO -> P01:1, P02:1, P03:1).
namespace LogiMarket.Domain.Catalogo.Visitantes;

public sealed class DesgloseFisicoVisitante : VisitanteCatalogoBase
{
    private readonly Dictionary<string, int> _desglose = new();
    public IReadOnlyDictionary<string, int> Desglose => _desglose;

    protected override void Acumular(ProductoSimple producto, int cantidad) =>
        _desglose[producto.Sku] = _desglose.GetValueOrDefault(producto.Sku) + cantidad;
}
