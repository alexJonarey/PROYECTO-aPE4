// PRUEBA DE CONCURRENCIA: dos cobros simultáneos del último SKU en stock; como máximo uno se confirma,
// el stock nunca es negativo y los pagos persistidos coinciden con los pedidos pagados.
using LogiMarket.Domain.Enums;
using LogiMarket.Infrastructure.Persistencia;
using LogiMarket.Tests.Soporte;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class ConcurrenciaTests
{
    [Fact]
    public async Task DosCobrosDelUltimoStock_UnoSolo_StockNoNegativo()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var fabrica = env.Proveedor.GetRequiredService<IDbContextFactory<LogiMarketDbContext>>();
        await using (var ctx = await fabrica.CreateDbContextAsync())
        {
            (await ctx.Productos.FirstAsync(p => p.Sku == "P05")).EstablecerStock(1);
            await ctx.SaveChangesAsync();
        }
        var a = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("P05", 1));
        var b = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P05", 1));

        var resultados = await Task.WhenAll(env.ConfirmarAsync(a), env.ConfirmarAsync(b));

        var exitos = resultados.Count(r => r.Exito);
        Assert.Equal(1, exitos);
        Assert.Equal(0, await env.StockAsync("P05"));
        Assert.Equal(1, await env.ContarPagosAsync());
    }
}
