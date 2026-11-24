// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IPedidoRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class PedidoRepositorio : IPedidoRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public PedidoRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public Task<Pedido?> ObtenerAsync(Guid id) =>
        _ctx.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Lineas).ThenInclude(l => l.Componentes)
            .Include(p => p.Historial)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Pedido>> ListarAsync() =>
        await _ctx.Pedidos.AsNoTracking().Include(p => p.Cliente).OrderByDescending(p => p.FechaCreacion).ToListAsync();

    public async Task AgregarAsync(Pedido pedido) => await _ctx.Pedidos.AddAsync(pedido);
}
