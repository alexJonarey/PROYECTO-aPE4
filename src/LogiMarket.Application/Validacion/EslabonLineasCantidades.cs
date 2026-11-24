// PATRÓN: Chain of Responsibility — eslabón 2: debe haber líneas y todas con cantidades positivas.
namespace LogiMarket.Application.Validacion;

public sealed class EslabonLineasCantidades : EslabonValidacionBase
{
    protected override ResultadoValidacion Evaluar(ContextoValidacion c)
    {
        if (c.Requerimientos.Count == 0)
            return ResultadoValidacion.Rechazo("LineasCantidades", "El pedido no tiene líneas.");
        var invalida = c.Requerimientos.FirstOrDefault(r => r.Value <= 0);
        return invalida.Key is null
            ? ResultadoValidacion.Ok
            : ResultadoValidacion.Rechazo("LineasCantidades", $"Cantidad inválida para {invalida.Key}.");
    }
}
