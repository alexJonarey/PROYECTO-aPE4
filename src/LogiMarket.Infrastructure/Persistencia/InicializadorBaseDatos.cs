// ROL: arranque de la BD: aplica migraciones EF Core (crea la base desde cero, sin editar tablas a mano)
// y ejecuta la semilla idempotente. Si el proyecto aún no tiene migraciones generadas usa EnsureCreated
// como respaldo; ver README para generar la migración InitialCreate con `dotnet ef`.
using LogiMarket.Application.Puertos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Infrastructure.Persistencia;

public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(IServiceProvider proveedor)
    {
        var fabrica = proveedor.GetRequiredService<IDbContextFactory<LogiMarketDbContext>>();
        var hasheador = proveedor.GetRequiredService<IHasheadorContrasena>();
        await using var ctx = await fabrica.CreateDbContextAsync();
        if (ctx.Database.GetMigrations().Any()) await ctx.Database.MigrateAsync();
        else await ctx.Database.EnsureCreatedAsync();
        await SembradorDatos.SembrarAsync(ctx, hasheador);
    }
}
