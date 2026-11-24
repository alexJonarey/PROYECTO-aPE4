// PATRÓN: Strategy — estrategia VIP (10 %). Aplica solo a clientes VIP.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Descuentos;

public sealed class PoliticaVip10 : IPoliticaDescuento
{
    public string Nombre => "VIP";
    public int Prioridad => 10;
    public decimal Tasa => 0.10m;
    public bool Aplica(ContextoDescuento contexto) => contexto.Categoria == CategoriaCliente.Vip;
}
