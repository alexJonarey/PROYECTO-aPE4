// PATRÓN: Prototype (creacional) — contrato.
// POR QUÉ: permite duplicar un objeto complejo sin conocer su clase concreta ni repetir su construcción.
namespace LogiMarket.Domain.Borrador;

public interface IPrototipo<T>
{
    T Clonar();
}
