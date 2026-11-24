// ROL: SEGUNDO PROVEEDOR simulado, sustituible por DI (LSP): mismo contrato y mismos resultados que el
// adaptador del legado. Con "fallo forzado" lanza una excepción (simula caída del proveedor) para
// demostrar la rama ERROR del Decorator y la consistencia de la Facade.
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Pagos;

namespace LogiMarket.Infrastructure.Pagos;

public sealed class PasarelaAlternativaSimulada : IPasarelaPago
{
    private readonly ConfiguracionDemostracion _config;

    public PasarelaAlternativaSimulada(ConfiguracionDemostracion config) => _config = config;

    public Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia)
    {
        if (_config.ForzarFalloCobro) throw new InvalidOperationException("Proveedor alternativo sin respuesta (fallo simulado).");
        if (monto <= 0) return Task.FromResult(new ResultadoCobro(false, "", "Monto inválido", "ALTERNATIVO"));
        return Task.FromResult(new ResultadoCobro(true, $"ALT-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}", "Aprobado", "ALTERNATIVO"));
    }
}
