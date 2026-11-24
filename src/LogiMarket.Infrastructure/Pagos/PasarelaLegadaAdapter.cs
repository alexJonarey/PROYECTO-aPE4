// PATRÓN: Adapter (estructural).
// POR QUÉ: convierte la API legada CobrarCentavos(long, string) en el contrato IPasarelaPago.CobrarAsync(decimal, clave)
// (dólares->centavos y texto->ResultadoCobro) SIN tocar el código legado. La aplicación no conoce CobrarCentavos.
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Pagos;

namespace LogiMarket.Infrastructure.Pagos;

public sealed class PasarelaLegadaAdapter : IPasarelaPago
{
    private readonly PasarelaLegadaSimulada _legado;
    private readonly ConfiguracionDemostracion _config;

    public PasarelaLegadaAdapter(PasarelaLegadaSimulada legado, ConfiguracionDemostracion config)
    {
        _legado = legado; _config = config;
    }

    public Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia)
    {
        _legado.ModoFallo = _config.ForzarFalloCobro;
        var centavos = (long)Math.Round(monto * 100m, MidpointRounding.AwayFromZero);
        var respuesta = _legado.CobrarCentavos(centavos, claveIdempotencia);
        var partes = respuesta.Split('|', 2);
        var ok = partes[0] == "OK";
        return Task.FromResult(new ResultadoCobro(ok, ok ? partes[1] : "", ok ? "Aprobado" : partes[1], "LEGADO"));
    }
}
