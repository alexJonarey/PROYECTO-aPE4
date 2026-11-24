// PATRÓN: Strategy (comportamental) — contrato de la estrategia.
// POR QUÉ: cada promoción es un objeto intercambiable con prioridad explícita; agregar una promoción nueva
// es crear una clase (Open/Closed), no editar una cadena de if/else en la calculadora.
namespace LogiMarket.Domain.Descuentos;

public interface IPoliticaDescuento
{
    string Nombre { get; }
    int Prioridad { get; }
    decimal Tasa { get; }
    bool Aplica(ContextoDescuento contexto);
}
