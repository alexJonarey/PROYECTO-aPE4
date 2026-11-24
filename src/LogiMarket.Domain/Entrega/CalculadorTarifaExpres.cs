// PATRÓN: Abstract Factory — producto concreto: tarifa EXPRÉS = USD 12.00.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class CalculadorTarifaExpres : ICalculadorTarifa
{
    public TipoEntrega Familia => TipoEntrega.Expres;
    public decimal Calcular() => 12.00m;
}
