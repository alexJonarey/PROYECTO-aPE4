// PATRÓN: Decorator (estructural).
// POR QUÉ: añade auditoría (INICIO -> resultado -> FIN/ERROR con un id de correlación) alrededor de
// CUALQUIER IPasarelaPago sin modificar el cobro concreto ni su resultado.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Pagos;

public sealed class AuditoriaPagoDecorator : IPasarelaPago
{
    private readonly IPasarelaPago _interna;
    private readonly IRegistradorAuditoria _auditoria;

    public AuditoriaPagoDecorator(IPasarelaPago interna, IRegistradorAuditoria auditoria)
    {
        _interna = interna; _auditoria = auditoria;
    }

    public async Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia)
    {
        var correlacion = Guid.NewGuid().ToString("N")[..8];
        await _auditoria.RegistrarAsync("PAGO", "COBRO_INICIO", $"Monto {monto:0.00} clave {claveIdempotencia}", correlacion);
        try
        {
            var r = await _interna.CobrarAsync(monto, claveIdempotencia);
            await _auditoria.RegistrarAsync("PAGO", "COBRO_FIN", $"{(r.Aprobado ? "APROBADO" : "RECHAZADO")} {r.Proveedor} ref {r.Referencia}: {r.Mensaje}", correlacion);
            return r;
        }
        catch (Exception ex)
        {
            await _auditoria.RegistrarAsync("PAGO", "COBRO_ERROR", ex.Message, correlacion);
            throw;
        }
    }
}
