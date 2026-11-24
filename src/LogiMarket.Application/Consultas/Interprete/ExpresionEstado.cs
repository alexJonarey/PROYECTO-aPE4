// PATRÓN: Interpreter — expresión TERMINAL: ESTADO = valor.
namespace LogiMarket.Application.Consultas.Interprete;

public sealed class ExpresionEstado : IExpresionFiltro
{
    private readonly string _valor;
    public ExpresionEstado(string valor) => _valor = valor;
    public bool Evaluar(PedidoResumenDto p) => string.Equals(p.Estado, _valor, StringComparison.OrdinalIgnoreCase);
}
