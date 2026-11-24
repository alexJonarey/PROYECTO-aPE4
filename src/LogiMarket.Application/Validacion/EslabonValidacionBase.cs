// PATRÓN: Chain of Responsibility — manejador base.
// POR QUÉ: encapsula "si yo rechazo, corto la cadena; si paso, delego al siguiente" (DRY). Cada eslabón
// concreto solo implementa su regla en Evaluar(). El primer error detiene la cadena.
namespace LogiMarket.Application.Validacion;

public abstract class EslabonValidacionBase : IEslabonValidacion
{
    private IEslabonValidacion? _siguiente;

    public IEslabonValidacion Enlazar(IEslabonValidacion siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public ResultadoValidacion Validar(ContextoValidacion contexto)
    {
        var r = Evaluar(contexto);
        if (!r.Valido) return r;
        return _siguiente?.Validar(contexto) ?? ResultadoValidacion.Ok;
    }

    protected abstract ResultadoValidacion Evaluar(ContextoValidacion contexto);
}
