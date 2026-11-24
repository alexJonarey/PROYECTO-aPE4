// PATRÓN: Abstract Factory — FÁBRICA CONCRETA de la familia EXPRÉS (12.00 USD / 1 día).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class FabricaEntregaExpres : IFabricaEntrega
{
    public TipoEntrega Tipo => TipoEntrega.Expres;
    public ICalculadorTarifa CrearCalculadorTarifa() => new CalculadorTarifaExpres();
    public ICalculadorPlazo CrearCalculadorPlazo() => new CalculadorPlazoExpres();
    public IConstructorEtiqueta CrearConstructorEtiqueta() => new ConstructorEtiquetaExpres();
}
