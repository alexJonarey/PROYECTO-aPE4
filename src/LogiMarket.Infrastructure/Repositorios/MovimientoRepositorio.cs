// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IMovimientoRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class MovimientoRepositorio : IMovimientoRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public MovimientoRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task AgregarAsync(MovimientoInventario movimiento) => await _ctx.Movimientos.AddAsync(movimiento);

    public async Task<IReadOnlyList<MovimientoInventario>> ListarAsync(string? sku = null, int maximo = 500)
    {
        IQueryable<MovimientoInventario> q = _ctx.Movimientos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(sku)) q = q.Where(m => m.Sku == sku);
        return await q.OrderByDescending(m => m.Fecha).Take(maximo).ToListAsync();
    }
}
