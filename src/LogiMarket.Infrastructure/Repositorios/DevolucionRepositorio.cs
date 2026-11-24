// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IDevolucionRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class DevolucionRepositorio : IDevolucionRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public DevolucionRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task AgregarAsync(Devolucion devolucion) => await _ctx.Devoluciones.AddAsync(devolucion);

    public Task<Devolucion?> ObtenerPorPedidoAsync(Guid pedidoId) => _ctx.Devoluciones.FirstOrDefaultAsync(d => d.PedidoId == pedidoId);
}
