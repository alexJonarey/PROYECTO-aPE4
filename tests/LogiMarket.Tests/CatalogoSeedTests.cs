
// PRUEBAS de catálogo/semilla: semilla idempotente, ciclos de kits rechazados por Application y snapshot de
// precios en pedidos ya registrados.
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Enums;
using LogiMarket.Infrastructure.Persistencia;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class CatalogoSeedTests
{
    [Fact]
    public async Task Semilla_EsIdempotente()
    {
        using var env = await EntornoPruebas.CrearAsync();
        await InicializadorBaseDatos.InicializarAsync(env.Proveedor);
        await InicializadorBaseDatos.InicializarAsync(env.Proveedor);
        var productos = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().ListarProductosAsync());
        var kits = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().ListarKitsAsync());
        Assert.Equal(5, productos.Count);
        Assert.Equal(2, kits.Count);
    }

    [Fact]
    public async Task ActualizarKit_ConCiclo_SeRechaza()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var r = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().ActualizarKitAsync("KIT_OFICINA", new[] { ("KIT_TELETRABAJO", 1) }));
        Assert.False(r.Exito);
        Assert.Contains("circular", r.Mensaje);
    }

    [Fact]
    public async Task CambiarPrecio_NoAlteraPedidoYaRegistrado()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P01", 1));
        var r = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().ActualizarProductoAsync("P01", "Mouse USB", "Periféricos", "x", 99m, 0.2m));
        Assert.True(r.Exito);
        Assert.Equal(25m, (await env.PedidoAsync(id)).Total);   // 20 + 5, snapshot intacto
    }

    [Fact]
    public async Task ProductoDuplicado_SeRechaza()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var r = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().CrearProductoAsync("p01", "Otro", "x", "x", 1m, 0m, 1));
        Assert.False(r.Exito);
    }

    [Fact]
    public async Task Ventas_NoPuedeEditarCatalogo()
    {
        using var env = await EntornoPruebas.CrearAsync(RolUsuario.Ventas);
        var r = await env.EnScope(sp => sp.GetRequiredService<CatalogoServicio>().CrearProductoAsync("P99", "Nuevo", "x", "x", 1m, 0m, 1));
        Assert.False(r.Exito);
    }
}
