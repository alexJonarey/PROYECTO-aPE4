// PATRÓN: Repository (arquitectura) — adaptador EF Core del puerto IUsuarioRepositorio.
// POR QUÉ: Application solo conoce la interfaz; los detalles de consultas EF/SQLite quedan aquí.
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Repositorios;

public sealed class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly LogiMarketDbContext _ctx;

    public UsuarioRepositorio(LogiMarketDbContext ctx) => _ctx = ctx;

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario) =>
        _ctx.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);

    public async Task AgregarAsync(Usuario usuario) => await _ctx.Usuarios.AddAsync(usuario);
}
