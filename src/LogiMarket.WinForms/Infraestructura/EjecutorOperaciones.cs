// ROL: crea un SCOPE de DI por operación de UI (una unidad de trabajo = un DbContext). Evita contextos
// de larga vida con datos obsoletos y mantiene a los formularios sin conocer EF Core.
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Infraestructura;

public sealed class EjecutorOperaciones
{
    private readonly IServiceScopeFactory _fabrica;

    public EjecutorOperaciones(IServiceScopeFactory fabrica) => _fabrica = fabrica;

    public async Task<T> EjecutarAsync<T>(Func<IServiceProvider, Task<T>> operacion)
    {
        using var scope = _fabrica.CreateScope();
        return await operacion(scope.ServiceProvider);
    }

    public async Task EjecutarSinResultadoAsync(Func<IServiceProvider, Task> operacion)
    {
        using var scope = _fabrica.CreateScope();
        await operacion(scope.ServiceProvider);
    }
}
