// PATRÓN: Interpreter — expresión TERMINAL: CLIENTE = texto.
namespace LogiMarket.Application.Consultas.Interprete;

public sealed class ExpresionCliente : IExpresionFiltro
{
    private readonly string _valor;
    public ExpresionCliente(string valor) => _valor = valor;
    public bool Evaluar(PedidoResumenDto p) => string.Equals(p.Cliente, _valor, StringComparison.OrdinalIgnoreCase);
}
