// PATRÓN: Abstract Factory — producto C de la familia de entrega (etiqueta/guía).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public interface IConstructorEtiqueta
{
    TipoEntrega Familia { get; }
    string Construir(string guia, string cliente, DateTime entregaEstimada);
}
