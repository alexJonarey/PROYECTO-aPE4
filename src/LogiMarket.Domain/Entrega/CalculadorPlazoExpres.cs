// PATRÓN: Abstract Factory — producto concreto: plazo EXPRÉS = 1 día.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class CalculadorPlazoExpres : ICalculadorPlazo
{
    public TipoEntrega Familia => TipoEntrega.Expres;
    public int Dias => 1;
    public DateTime Estimar(DateTime desde) => desde.AddDays(Dias);
}
