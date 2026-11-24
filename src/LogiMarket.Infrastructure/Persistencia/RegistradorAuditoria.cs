// ROL: adaptador del puerto IRegistradorAuditoria. Usa IDbContextFactory => una conexión/contexto
// INDEPENDIENTE por registro, así la evidencia sobrevive a un rollback y es segura como singleton.
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Persistencia;

public sealed class RegistradorAuditoria : IRegistradorAuditoria
{
    private readonly IDbContextFactory<LogiMarketDbContext> _fabrica;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;

    public RegistradorAuditoria(IDbContextFactory<LogiMarketDbContext> fabrica, ISesionUsuario sesion, IReloj reloj)
    {
        _fabrica = fabrica; _sesion = sesion; _reloj = reloj;
    }

    public async Task RegistrarAsync(string tipo, string accion, string detalle, string? correlacion = null)
    {
        await using var ctx = await _fabrica.CreateDbContextAsync();
        ctx.Auditorias.Add(new Auditoria(_reloj.Ahora, _sesion.Actual?.Nombre ?? "sistema", tipo, accion, detalle, correlacion));
        await ctx.SaveChangesAsync();
    }
}
