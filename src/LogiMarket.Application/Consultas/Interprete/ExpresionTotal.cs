// PATRÓN: Interpreter — expresión TERMINAL: TOTAL <op> número.
namespace LogiMarket.Application.Consultas.Interprete;

public sealed class ExpresionTotal : IExpresionFiltro
{
    private readonly OperadorComparacion _op;
    private readonly decimal _valor;

    public ExpresionTotal(OperadorComparacion op, decimal valor) { _op = op; _valor = valor; }

    public bool Evaluar(PedidoResumenDto p) => _op switch
    {
        OperadorComparacion.Igual => p.Total == _valor,
        OperadorComparacion.MayorIgual => p.Total >= _valor,
        OperadorComparacion.MenorIgual => p.Total <= _valor,
        OperadorComparacion.Mayor => p.Total > _valor,
        _ => p.Total < _valor
    };
}
