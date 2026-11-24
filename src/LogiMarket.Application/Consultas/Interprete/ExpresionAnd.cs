// PATRÓN: Interpreter — expresión NO TERMINAL: A AND B.
namespace LogiMarket.Application.Consultas.Interprete;

public sealed class ExpresionAnd : IExpresionFiltro
{
    private readonly IExpresionFiltro _izq, _der;
    public ExpresionAnd(IExpresionFiltro izq, IExpresionFiltro der) { _izq = izq; _der = der; }
    public bool Evaluar(PedidoResumenDto p) => _izq.Evaluar(p) && _der.Evaluar(p);
}
