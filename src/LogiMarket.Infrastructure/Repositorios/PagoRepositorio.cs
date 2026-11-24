// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IPagoRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class PagoRepositorio : IPagoRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public PagoRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public Task<Pago?> ObtenerPorClaveAsync(string claveIdempotencia) =>
        _ctx.Pagos.FirstOrDefaultAsync(p => p.ClaveIdempotencia == claveIdempotencia);

    public Task<Pago?> ObtenerPorPedidoAsync(Guid pedidoId) => _ctx.Pagos.FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

    public async Task<IReadOnlyList<Pago>> ListarAsync() => await _ctx.Pagos.AsNoTracking().ToListAsync();

    public async Task AgregarAsync(Pago pago) => await _ctx.Pagos.AddAsync(pago);
}
