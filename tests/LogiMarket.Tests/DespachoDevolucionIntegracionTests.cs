// PRUEBAS DE INTEGRACIÓN de despacho (Abstract Factory) y devolución (Template Method) con BD real.
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Consultas;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class DespachoDevolucionIntegracionTests
{
    private static Task<LogiMarket.Application.Common.Resultado<decimal>> Devolver(EntornoPruebas env, Guid id, MotivoDevolucion m, bool sinUso) =>
        env.EnScope(sp => sp.GetRequiredService<ProcesarDevolucionServicio>().ProcesarAsync(id, m, sinUso));

    [Fact]
    public async Task Despachar_SinPago_Rechaza_SinCambios()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var r = await env.DespacharAsync(id);
        Assert.False(r.Exito);
        Assert.Equal(EstadoPedido.Borrador, (await env.PedidoAsync(id)).Estado);
    }

    [Fact]
    public async Task Despacho_Expres_GeneraGuiaYEtiquetaExpres_ConSeguimiento()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Expres, ("P03", 1));
        await env.ConfirmarAsync(id);
        var r = await env.DespacharAsync(id);
        Assert.True(r.Exito);
        var seg = await env.EnScope(sp => sp.GetRequiredService<ConsultasPedidoServicio>().SeguimientoPorGuiaAsync(r.Valor!));
        Assert.NotNull(seg);
        Assert.Contains("EXPRES", seg!.Etiqueta);
        Assert.Equal(ConstructorDatos.T0.AddDays(1), seg.Estimada);
        Assert.Equal(22m, (await env.PedidoAsync(id)).Total);   // 10 + tarifa 12
    }

    [Fact]
    public async Task Devolucion_Defecto_Dia20_ReintegraStockYReembolsa54()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.EntregadoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        env.Reloj.Avanzar(20);
        var r = await Devolver(env, id, MotivoDevolucion.Defecto, false);
        Assert.True(r.Exito, r.Mensaje);
        Assert.Equal(54m, r.Valor);
        Assert.Equal((8, 5, 20), (await env.StockAsync("P01"), await env.StockAsync("P02"), await env.StockAsync("P03")));
        Assert.True((await env.PedidoAsync(id)).EstaDevuelto);
    }

    [Fact]
    public async Task Devolucion_Repetida_NoReintegraDosVeces()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.EntregadoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        Assert.True((await Devolver(env, id, MotivoDevolucion.Defecto, false)).Exito);
        Assert.False((await Devolver(env, id, MotivoDevolucion.Defecto, false)).Exito);
        Assert.Equal(8, await env.StockAsync("P01"));
    }

    [Fact]
    public async Task Devolucion_Arrepentimiento_Dia10_Rechaza_SinEfectos()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.EntregadoAsync("Luis", TipoEntrega.Estandar, ("P01", 2));
        env.Reloj.Avanzar(10);
        var r = await Devolver(env, id, MotivoDevolucion.Arrepentimiento, true);
        Assert.False(r.Exito);
        Assert.Equal(6, await env.StockAsync("P01"));
        Assert.False((await env.PedidoAsync(id)).EstaDevuelto);
    }

    [Fact]
    public async Task Devolucion_PedidoNoEntregado_Rechaza()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        await env.ConfirmarAsync(id);
        Assert.False((await Devolver(env, id, MotivoDevolucion.Defecto, false)).Exito);
    }

    [Fact]
    public async Task Mayorista_DiezUnidadesP03_Total90_Y_Stock10()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Carmen", TipoEntrega.Estandar, ("P03", 10));
        Assert.True((await env.ConfirmarAsync(id)).Exito);
        Assert.Equal(90m, (await env.PedidoAsync(id)).Total);
        Assert.Equal(10, await env.StockAsync("P03"));
    }
}
