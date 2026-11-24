// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IOutboxRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class OutboxRepositorio : IOutboxRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public OutboxRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task AgregarAsync(EventoOutbox evento) => await _ctx.EventosOutbox.AddAsync(evento);

    public async Task<IReadOnlyList<EventoOutbox>> ObtenerPendientesAsync(int maximo) =>
        await _ctx.EventosOutbox.Where(e => e.FechaProcesado == null).OrderBy(e => e.FechaCreacion).Take(maximo).ToListAsync();

    public Task<int> ContarPendientesAsync() => _ctx.EventosOutbox.CountAsync(e => e.FechaProcesado == null);
}
