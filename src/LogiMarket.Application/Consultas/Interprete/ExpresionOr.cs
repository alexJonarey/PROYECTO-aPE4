// PATRÓN: Interpreter — expresión NO TERMINAL: A OR B.
namespace LogiMarket.Application.Consultas.Interprete;

public sealed class ExpresionOr : IExpresionFiltro
{
    private readonly IExpresionFiltro _izq, _der;
    public ExpresionOr(IExpresionFiltro izq, IExpresionFiltro der) { _izq = izq; _der = der; }
    public bool Evaluar(PedidoResumenDto p) => _izq.Evaluar(p) || _der.Evaluar(p);
}
