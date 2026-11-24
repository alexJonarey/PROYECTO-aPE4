// PATRÓN: Strategy — estrategia NORMAL (0 %). Prioridad más baja: aplica siempre como valor por defecto.
namespace LogiMarket.Domain.Descuentos;

public sealed class PoliticaSinDescuento : IPoliticaDescuento
{
    public string Nombre => "NORMAL";
    public int Prioridad => 0;
    public decimal Tasa => 0m;
    public bool Aplica(ContextoDescuento contexto) => true;
}
