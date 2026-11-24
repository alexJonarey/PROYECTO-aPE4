// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IProductoRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class ProductoRepositorio : IProductoRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public ProductoRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public Task<Producto?> ObtenerPorSkuAsync(string sku) => _ctx.Productos.FirstOrDefaultAsync(p => p.Sku == sku);

    public async Task<IReadOnlyList<Producto>> ListarAsync(string? filtro = null)
    {
        IQueryable<Producto> q = _ctx.Productos;
        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim().ToUpper();
            q = q.Where(p => p.Sku.ToUpper().Contains(f) || p.Nombre.ToUpper().Contains(f));
        }
        return await q.OrderBy(p => p.Sku).ToListAsync();
    }

    public async Task<IReadOnlyList<Producto>> ObtenerPorSkusAsync(IEnumerable<string> skus)
    {
        var lista = skus.ToList();
        return await _ctx.Productos.Where(p => lista.Contains(p.Sku)).ToListAsync();
    }

    public async Task AgregarAsync(Producto producto) => await _ctx.Productos.AddAsync(producto);

    public void Eliminar(Producto producto) => _ctx.Productos.Remove(producto);
}
