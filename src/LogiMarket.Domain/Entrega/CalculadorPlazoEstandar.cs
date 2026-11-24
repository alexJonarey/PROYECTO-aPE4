// PATRÓN: Abstract Factory — producto concreto: plazo ESTÁNDAR = 3 días.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class CalculadorPlazoEstandar : ICalculadorPlazo
{
    public TipoEntrega Familia => TipoEntrega.Estandar;
    public int Dias => 3;
    public DateTime Estimar(DateTime desde) => desde.AddDays(Dias);
}
