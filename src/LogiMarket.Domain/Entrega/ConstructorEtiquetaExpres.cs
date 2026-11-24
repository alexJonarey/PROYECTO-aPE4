// PATRÓN: Abstract Factory — producto concreto: etiqueta EXPRÉS (prioridad, entrega en 1 día).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class ConstructorEtiquetaExpres : IConstructorEtiqueta
{
    public TipoEntrega Familia => TipoEntrega.Expres;

    public string Construir(string guia, string cliente, DateTime entregaEstimada) =>
        $"[EXPRES-PRIORIDAD] Guía {guia} | Cliente: {cliente} | Entrega estimada: {entregaEstimada:yyyy-MM-dd} | Servicio aéreo prioritario";
}
