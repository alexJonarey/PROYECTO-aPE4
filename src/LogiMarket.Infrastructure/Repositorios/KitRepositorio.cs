// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IKitRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class KitRepositorio : IKitRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public KitRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task<IReadOnlyList<Kit>> ListarAsync() =>
        await _ctx.Kits.Include(k => k.Componentes).OrderBy(k => k.Sku).ToListAsync();

    public Task<Kit?> ObtenerPorSkuAsync(string sku) =>
        _ctx.Kits.Include(k => k.Componentes).FirstOrDefaultAsync(k => k.Sku == sku);

    public async Task AgregarAsync(Kit kit) => await _ctx.Kits.AddAsync(kit);

    public void Eliminar(Kit kit) => _ctx.Kits.Remove(kit);
}
