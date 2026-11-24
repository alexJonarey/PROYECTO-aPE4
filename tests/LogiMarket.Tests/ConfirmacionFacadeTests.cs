// PRUEBAS DE INTEGRACIÓN de la Facade con SQLite real: importes, stock, idempotencia, rechazos y atomicidad.
using LogiMarket.Application.Comandos;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class ConfirmacionFacadeTests
{
    [Fact]
    public async Task AnaVip_KitTeletrabajo_Paga59_YDescuentaStockUnaVez()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.True(r.Exito, r.Mensaje);
        var p = await env.PedidoAsync(id);
        Assert.Equal(EstadoPedido.Pagado, p.Estado);
        Assert.Equal(59m, p.Total);
        Assert.Equal((7, 4, 19), (await env.StockAsync("P01"), await env.StockAsync("P02"), await env.StockAsync("P03")));
        Assert.Equal(1, await env.ContarPagosAsync());
    }

    [Fact]
    public async Task MismaClave_NoCobraDosVeces_NiDescuentaDosVeces()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P01", 2));
        var r1 = await env.ConfirmarAsync(id, "clave-1");
        var r2 = await env.ConfirmarAsync(id, "clave-1");
        Assert.True(r1.Exito && r2.Exito);
        Assert.Equal(r1.Valor!.ReferenciaPago, r2.Valor!.ReferenciaPago);
        Assert.Equal(1, await env.ContarPagosAsync());
        Assert.Equal(6, await env.StockAsync("P01"));
    }

    [Fact]
    public async Task OtraClaveSobrePedidoPagado_SeRechaza()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P01", 1));
        Assert.True((await env.ConfirmarAsync(id, "a")).Exito);
        var r = await env.ConfirmarAsync(id, "b");
        Assert.False(r.Exito);
        Assert.Equal(1, await env.ContarPagosAsync());
        Assert.Equal(7, await env.StockAsync("P01"));
    }

    [Fact]
    public async Task StockInsuficiente_Rechaza_SinPagoNiCambios()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P02", 6));   // stock P02 = 5
        var r = await env.ConfirmarAsync(id);
        Assert.False(r.Exito);
        Assert.Contains("requerido 6, disponible 5", r.Mensaje);
        Assert.Equal(0, await env.ContarPagosAsync());
        Assert.Equal(5, await env.StockAsync("P02"));
        Assert.Equal(EstadoPedido.Borrador, (await env.PedidoAsync(id)).Estado);
    }

    [Fact]
    public async Task CobroRechazado_ConservaEstadoYStock()
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.ForzarFalloCobro = true;
        var id = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.False(r.Exito);
        Assert.Equal(EstadoPedido.Borrador, (await env.PedidoAsync(id)).Estado);
        Assert.Equal(8, await env.StockAsync("P01"));
        Assert.Equal(0, await env.ContarPagosAsync());
    }

    [Fact]
    public async Task ExcepcionDelProveedor_NoDejaEfectosParciales()
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.Proveedor = LogiMarket.Application.Configuracion.ProveedorPagoDemo.Alternativo;
        env.Config.ForzarFalloCobro = true;   // el alternativo LANZA excepción
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Expres, ("P01", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.False(r.Exito);
        Assert.Equal(8, await env.StockAsync("P01"));
        Assert.Equal(0, await env.ContarPagosAsync());
        Assert.Equal(1, await env.ContarAuditoriaAsync("COBRO_ERROR"));
    }

    [Fact]
    public async Task ComandoConfirmar_RegistraHistorialEnElInvocador()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var invocador = env.Proveedor.GetRequiredService<InvocadorComandos>();
        var r = await env.EnScope(sp => invocador.EjecutarAsync(new ConfirmarPedidoCommand(sp.GetRequiredService<ConfirmacionPedidoFacade>(), id, "k1")));
        Assert.True(r.Exito);
        var reg = Assert.Single(invocador.Historial);
        Assert.Equal("ConfirmarPedido", reg.Comando);
        Assert.Contains("k1", reg.Entrada);
    }

    [Fact]
    public async Task CancelarPedidoPagado_Rechaza_YBorradorSePuedeCancelar()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var pagado = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        await env.ConfirmarAsync(pagado);
        var borrador = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var r1 = await env.EnScope(sp => new CancelarPedidoCommand(sp.GetRequiredService<CancelarPedidoServicio>(), pagado).EjecutarAsync());
        var r2 = await env.EnScope(sp => new CancelarPedidoCommand(sp.GetRequiredService<CancelarPedidoServicio>(), borrador).EjecutarAsync());
        Assert.False(r1.Exito); Assert.True(r2.Exito);
        Assert.Equal(EstadoPedido.Pagado, (await env.PedidoAsync(pagado)).Estado);
    }

    [Fact]
    public async Task ValidarPedido_SinStock_ReportaEslabon_YConStockPasaAValidado()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var mal = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P02", 6));
        var bien = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P02", 2));
        var r1 = await env.EnScope(sp => sp.GetRequiredService<LogiMarket.Application.Pedidos.PedidoServicio>().ValidarAsync(mal));
        var r2 = await env.EnScope(sp => sp.GetRequiredService<LogiMarket.Application.Pedidos.PedidoServicio>().ValidarAsync(bien));
        Assert.False(r1.Exito); Assert.StartsWith("[Stock]", r1.Mensaje);
        Assert.True(r2.Exito);
        Assert.Equal(EstadoPedido.Validado, (await env.PedidoAsync(bien)).Estado);
    }
}
