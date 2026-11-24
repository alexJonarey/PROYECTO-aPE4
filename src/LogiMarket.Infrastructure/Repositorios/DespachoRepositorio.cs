// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IDespachoRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class DespachoRepositorio : IDespachoRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public DespachoRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task AgregarAsync(Despacho despacho) => await _ctx.Despachos.AddAsync(despacho);

    public Task<Despacho?> ObtenerPorGuiaAsync(string guia) => _ctx.Despachos.FirstOrDefaultAsync(d => d.Guia == guia);

    public Task<Despacho?> ObtenerPorPedidoAsync(Guid pedidoId) => _ctx.Despachos.FirstOrDefaultAsync(d => d.PedidoId == pedidoId);
}
