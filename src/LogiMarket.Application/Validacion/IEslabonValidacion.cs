// PATRÓN: Chain of Responsibility (comportamental) — contrato del manejador.
namespace LogiMarket.Application.Validacion;

public interface IEslabonValidacion
{
    IEslabonValidacion Enlazar(IEslabonValidacion siguiente);
    ResultadoValidacion Validar(ContextoValidacion contexto);
}
