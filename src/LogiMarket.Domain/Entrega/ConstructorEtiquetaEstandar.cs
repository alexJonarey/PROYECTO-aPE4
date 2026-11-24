// PATRÓN: Abstract Factory — producto concreto: etiqueta ESTÁNDAR (servicio terrestre).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class ConstructorEtiquetaEstandar : IConstructorEtiqueta
{
    public TipoEntrega Familia => TipoEntrega.Estandar;

    public string Construir(string guia, string cliente, DateTime entregaEstimada) =>
        $"[ESTANDAR] Guía {guia} | Cliente: {cliente} | Entrega estimada: {entregaEstimada:yyyy-MM-dd} | Servicio terrestre";
}
