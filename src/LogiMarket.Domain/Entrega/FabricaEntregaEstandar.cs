// PATRÓN: Abstract Factory — FÁBRICA CONCRETA de la familia ESTÁNDAR (5.00 USD / 3 días).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class FabricaEntregaEstandar : IFabricaEntrega
{
    public TipoEntrega Tipo => TipoEntrega.Estandar;
    public ICalculadorTarifa CrearCalculadorTarifa() => new CalculadorTarifaEstandar();
    public ICalculadorPlazo CrearCalculadorPlazo() => new CalculadorPlazoEstandar();
    public IConstructorEtiqueta CrearConstructorEtiqueta() => new ConstructorEtiquetaEstandar();
}
