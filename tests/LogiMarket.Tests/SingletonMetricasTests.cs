// PRUEBAS de Singleton (vía DI) y thread-safety de MetricasSesion.
using LogiMarket.Application.Metricas;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class SingletonMetricasTests
{
    [Fact]
    public async Task ElContenedorEntregaUnaUnicaInstancia()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var a = env.Proveedor.GetRequiredService<MetricasSesion>();
        using var scope = env.Proveedor.CreateScope();
        Assert.Same(a, scope.ServiceProvider.GetRequiredService<MetricasSesion>());
    }

    [Fact]
    public void ContadoresSonThreadSafe()
    {
        var m = new MetricasSesion();
        Parallel.For(0, 1000, _ => m.RegistrarPedidoPagado(1.5m));
        Assert.Equal(1000, m.PedidosPagados);
        Assert.Equal(1500m, m.TotalVendido);
    }
}
