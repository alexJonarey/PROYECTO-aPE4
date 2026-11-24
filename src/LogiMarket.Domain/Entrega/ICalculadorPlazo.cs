// PATRÓN: Abstract Factory — producto B de la familia de entrega (plazo estimado).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public interface ICalculadorPlazo
{
    TipoEntrega Familia { get; }
    int Dias { get; }
    DateTime Estimar(DateTime desde);
}
