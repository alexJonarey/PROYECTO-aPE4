// PATRÓN: Interpreter (comportamental) — expresión abstracta del árbol de sintaxis.
// POR QUÉ: el filtro de consultas tiene una gramática acotada; cada regla es una clase que se evalúa sobre
// un pedido. NUNCA se concatena SQL: el texto se convierte en árbol de objetos.
namespace LogiMarket.Application.Consultas.Interprete;

public interface IExpresionFiltro
{
    bool Evaluar(PedidoResumenDto pedido);
}
