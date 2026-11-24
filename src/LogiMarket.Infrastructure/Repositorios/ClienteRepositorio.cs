// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IClienteRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class ClienteRepositorio : IClienteRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public ClienteRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public Task<Cliente?> ObtenerAsync(Guid id) => _ctx.Clientes.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IReadOnlyList<Cliente>> ListarAsync(string? filtro = null)
    {
        IQueryable<Cliente> q = _ctx.Clientes;
        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim().ToUpper();
            q = q.Where(c => c.Nombre.ToUpper().Contains(f) || c.Email.ToUpper().Contains(f));
        }
        return await q.OrderBy(c => c.Nombre).ToListAsync();
    }

    public async Task AgregarAsync(Cliente cliente) => await _ctx.Clientes.AddAsync(cliente);
}
