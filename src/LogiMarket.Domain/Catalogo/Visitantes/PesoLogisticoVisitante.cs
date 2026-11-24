// PATRÓN: Visitor — visitante concreto #2.
// POR QUÉ: estima el peso logístico total (KIT_TELETRABAJO = 0.20 + 0.70 + 0.10 = 1.00 kg).
namespace LogiMarket.Domain.Catalogo.Visitantes;

public sealed class PesoLogisticoVisitante : VisitanteCatalogoBase
{
    public decimal PesoTotal { get; private set; }

    protected override void Acumular(ProductoSimple producto, int cantidad) => PesoTotal += producto.Peso * cantidad;
}
