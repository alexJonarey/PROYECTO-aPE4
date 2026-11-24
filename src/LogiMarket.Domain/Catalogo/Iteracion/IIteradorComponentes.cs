// PATRÓN: Iterator (comportamental) — contrato del iterador.
// POR QUÉ: permite recorrer los componentes físicos de un kit anidado sin entregar la colección interna.
namespace LogiMarket.Domain.Catalogo.Iteracion;

public interface IIteradorComponentes
{
    bool HaySiguiente { get; }
    ComponenteFisico Siguiente();
}
