// PATRÓN: Abstract Factory (creacional) — contrato de la fábrica abstracta.
// POR QUÉ: produce una FAMILIA de objetos compatibles (tarifa + plazo + etiqueta). El caso de uso pide
// todo a una sola fábrica, por lo que no puede mezclar por error piezas ESTÁNDAR con piezas EXPRÉS.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public interface IFabricaEntrega
{
    TipoEntrega Tipo { get; }
    ICalculadorTarifa CrearCalculadorTarifa();
    ICalculadorPlazo CrearCalculadorPlazo();
    IConstructorEtiqueta CrearConstructorEtiqueta();
}
