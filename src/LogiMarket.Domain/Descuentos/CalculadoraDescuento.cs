// PATRÓN: Strategy — CONTEXTO.
// POR QUÉ: recibe las políticas por constructor (DIP/OCP), elige UNA por prioridad (nunca acumula) y
// delega el cálculo. No contiene condiciones de promociones concretas.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Descuentos;

public sealed class CalculadoraDescuento
{
    private readonly IReadOnlyList<IPoliticaDescuento> _politicas;

    public CalculadoraDescuento(IEnumerable<IPoliticaDescuento> politicas)
    {
        _politicas = politicas.OrderByDescending(p => p.Prioridad).ToList();
        if (_politicas.Count == 0) throw new ArgumentException("Se requiere al menos una política de descuento.");
    }

    public ResultadoDescuento Calcular(decimal subtotal, ContextoDescuento contexto)
    {
        var politica = _politicas.First(p => p.Aplica(contexto));
        return new ResultadoDescuento(politica.Nombre, politica.Tasa, Dinero.Redondear(subtotal * politica.Tasa));
    }
}
