// ROL: fábrica de tiempo de DISEÑO para `dotnet ef migrations add`. Permite generar migraciones desde
// Infrastructure sin arrancar WinForms.
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LogiMarket.Infrastructure.Persistencia;

public sealed class LogiMarketDbContextFactory : IDesignTimeDbContextFactory<LogiMarketDbContext>
{
    public LogiMarketDbContext CreateDbContext(string[] args)
    {
        var opciones = new DbContextOptionsBuilder<LogiMarketDbContext>().UseSqlite("Data Source=logimarket-diseno.db").Options;
        return new LogiMarketDbContext(opciones);
    }
}
