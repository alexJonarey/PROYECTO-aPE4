// PATRÓN: Proxy (estructural) — PROXY DE PROTECCIÓN.
// POR QUÉ: verifica el rol (VENTAS/ADMIN) ANTES de delegar al Decorator y al Adapter. Si el rol no
// alcanza, nunca se invoca la pasarela ni se produce LOG de cobro. Funciona también desde pruebas
// sin WinForms porque vive en Application.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Pagos;

public sealed class PagoAutorizadoProxy : IPasarelaPago
{
    private readonly IPasarelaPago _real;
    private readonly ISesionUsuario _sesion;
    private readonly IRegistradorAuditoria _auditoria;

    public PagoAutorizadoProxy(IPasarelaPago real, ISesionUsuario sesion, IRegistradorAuditoria auditoria)
    {
        _real = real; _sesion = sesion; _auditoria = auditoria;
    }

    public async Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia)
    {
        var rol = _sesion.Actual?.Rol;
        if (rol is not (RolUsuario.Ventas or RolUsuario.Admin))
        {
            // Auditoría de SEGURIDAD separada (no es un LOG de cobro).
            await _auditoria.RegistrarAsync("SEGURIDAD", "COBRO_DENEGADO", $"Rol {rol?.ToString() ?? "sin sesión"} intentó cobrar {monto:0.00}.");
            throw new AccesoDenegadoException("Solo VENTAS o ADMIN pueden realizar cobros.");
        }
        return await _real.CobrarAsync(monto, claveIdempotencia);
    }
}
