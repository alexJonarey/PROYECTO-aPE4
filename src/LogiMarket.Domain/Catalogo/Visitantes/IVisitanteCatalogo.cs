// PATRÓN: Visitor (comportamental) — contrato del visitante.
// POR QUÉ: permite añadir operaciones nuevas sobre el catálogo (desglose, peso, etc.) SIN agregar
// esos reportes a cada clase ProductoSimple/KitCompuesto (Open/Closed).
namespace LogiMarket.Domain.Catalogo.Visitantes;

public interface IVisitanteCatalogo
{
    void VisitarProducto(ProductoSimple producto);
    void VisitarKit(KitCompuesto kit);
}
