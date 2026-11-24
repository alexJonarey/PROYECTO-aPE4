// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IAuditoriaRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class AuditoriaRepositorio : IAuditoriaRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public AuditoriaRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task<IReadOnlyList<Auditoria>> ListarAsync(int maximo = 500, string? tipo = null)
    {
        IQueryable<Auditoria> q = _ctx.Auditorias.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(a => a.Tipo == tipo);
        return await q.OrderByDescending(a => a.Fecha).Take(maximo).ToListAsync();
    }
}
