// PATRÓN: Strategy — estrategia MAYORISTA (15 %). Aplica con >= 10 unidades físicas finales,
// sin importar la categoría del cliente. Prioridad MAYOR que VIP (si coinciden gana MAYORISTA).
namespace LogiMarket.Domain.Descuentos;

public sealed class PoliticaMayorista15 : IPoliticaDescuento
{
    public string Nombre => "MAYORISTA";
    public int Prioridad => 20;
    public decimal Tasa => 0.15m;
    public bool Aplica(ContextoDescuento contexto) => contexto.UnidadesFisicas >= 10;
}
