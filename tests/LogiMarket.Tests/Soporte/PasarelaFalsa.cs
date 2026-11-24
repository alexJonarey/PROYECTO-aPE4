// ROL: doble de prueba de IPasarelaPago: cuenta invocaciones y puede aprobar, rechazar o lanzar.
using LogiMarket.Application.Pagos;

namespace LogiMarket.Tests.Soporte;

public sealed class PasarelaFalsa : IPasarelaPago
{
    public int Llamadas { get; private set; }
    public bool Lanzar { get; set; }

    public Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia)
    {
        Llamadas++;
        if (Lanzar) throw new InvalidOperationException("caída simulada");
        return Task.FromResult(new ResultadoCobro(true, "FAKE-1", "ok", "FALSA"));
    }
}
