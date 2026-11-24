// PATRÓN: Chain of Responsibility — eslabón 1: el cliente debe existir y estar activo.
namespace LogiMarket.Application.Validacion;

public sealed class EslabonClienteActivo : EslabonValidacionBase
{
    protected override ResultadoValidacion Evaluar(ContextoValidacion c) =>
        c.Cliente is { Activo: true }
            ? ResultadoValidacion.Ok
            : ResultadoValidacion.Rechazo("ClienteActivo", "El pedido requiere un cliente activo.");
}
