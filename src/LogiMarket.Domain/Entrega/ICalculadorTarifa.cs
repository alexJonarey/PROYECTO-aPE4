// PATRÓN: Abstract Factory — producto A de la familia de entrega (tarifa).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public interface ICalculadorTarifa
{
    TipoEntrega Familia { get; }
    decimal Calcular();
}
