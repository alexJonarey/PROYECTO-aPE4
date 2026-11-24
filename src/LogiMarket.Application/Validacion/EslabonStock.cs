// PATRÓN: Chain of Responsibility — eslabón 3: existencias suficientes por SKU final (kits ya expandidos).
namespace LogiMarket.Application.Validacion;

public sealed class EslabonStock : EslabonValidacionBase
{
    protected override ResultadoValidacion Evaluar(ContextoValidacion c)
    {
        foreach (var (sku, requerido) in c.Requerimientos.OrderBy(r => r.Key))
        {
            var disponible = c.Stock.GetValueOrDefault(sku);
            if (disponible < requerido)
                return ResultadoValidacion.Rechazo("Stock", $"Stock insuficiente de {sku}: requerido {requerido}, disponible {disponible}.");
        }
        return ResultadoValidacion.Ok;
    }
}
