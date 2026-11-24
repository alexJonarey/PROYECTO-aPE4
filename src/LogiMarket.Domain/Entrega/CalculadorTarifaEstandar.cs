// PATRÓN: Abstract Factory — producto concreto: tarifa ESTÁNDAR = USD 5.00.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class CalculadorTarifaEstandar : ICalculadorTarifa
{
    public TipoEntrega Familia => TipoEntrega.Estandar;
    public decimal Calcular() => 5.00m;
}
