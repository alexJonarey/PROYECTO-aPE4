// PRUEBAS que completan la matriz de aceptación: P03 (Luis EXPRÉS), P13 (Builder),
// P32 (promoción nueva sin editar la calculadora) y P38 (LSP / ISP / DIP).
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Pagos;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Descuentos;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Enums;
using LogiMarket.Domain.Pedidos;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class CasosPendientesTests
{
    // ---------- P03: Luis NORMAL, P04 x2 + P05 x2, EXPRÉS = 102.00 ----------
    [Fact]
    public async Task P03_Luis_Normal_P04x2_P05x2_Expres_Total102()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Expres, ("P04", 2), ("P05", 2));
        var r = await env.ConfirmarAsync(id);
        Assert.True(r.Exito, r.Mensaje);

        var p = await env.PedidoAsync(id);
        Assert.Equal(90m, p.Subtotal);      // 80.00 + 10.00
        Assert.Equal(0m, p.Descuento);
        Assert.Equal(12m, p.Tarifa);
        Assert.Equal(102m, p.Total);
        Assert.Equal(EstadoPedido.Pagado, p.Estado);
        Assert.Equal((2, 28), (await env.StockAsync("P04"), await env.StockAsync("P05")));
        Assert.Equal(1, await env.ContarPagosAsync());
    }

    // ---------- P13: Builder ----------
    private static PedidoBuilder BuilderBase() =>
        new(ConstructorDatos.Cotizador());

    [Fact]
    public void P13_Builder_SinCliente_Rechaza()
    {
        var b = BuilderBase().ConEntrega(new FabricaEntregaEstandar())
            .AgregarLinea(ConstructorDatos.CatalogoGuia()["P01"], 1);
        Assert.Throws<ReglaNegocioException>(() => b.Construir());
    }

    [Fact]
    public void P13_Builder_SinLineas_Rechaza()
    {
        var b = BuilderBase().ConEntrega(new FabricaEntregaEstandar())
            .ConCliente(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip));
        Assert.Throws<ReglaNegocioException>(() => b.Construir());
    }

    [Fact]
    public void P13_Builder_SinEntrega_Rechaza()
    {
        var b = BuilderBase().ConCliente(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip))
            .AgregarLinea(ConstructorDatos.CatalogoGuia()["P01"], 1);
        Assert.Throws<ReglaNegocioException>(() => b.Construir());
    }

    [Fact]
    public void P13_Builder_Completo_CreaPedidoValido()
    {
        var cat = ConstructorDatos.CatalogoGuia();
        var p = BuilderBase()
            .ConCliente(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip))
            .ConEntrega(new FabricaEntregaEstandar())
            .AgregarLinea(cat["KIT_TELETRABAJO"], 1)
            .AgregarLinea(cat["P01"], 2)
            .ConAuditoria(ConstructorDatos.T0, "prueba")
            .Construir();
        Assert.Equal(EstadoPedido.Borrador, p.Estado);
        Assert.Equal(2, p.Lineas.Count);
    }

    // ---------- P32: promoción nueva SIN editar CalculadoraDescuento ----------
    private sealed class PoliticaTresOMas5 : IPoliticaDescuento
    {
        public string Nombre => "TRES_O_MAS";
        public int Prioridad => 15;               // entre VIP (10) y MAYORISTA (20)
        public decimal Tasa => 0.05m;
        public bool Aplica(ContextoDescuento c) => c.UnidadesFisicas >= 3;
    }

    private static CalculadoraDescuento CalculadoraConNueva() =>
        new(new IPoliticaDescuento[]
        {
            new PoliticaSinDescuento(), new PoliticaVip10(), new PoliticaMayorista15(), new PoliticaTresOMas5()
        });

    [Fact]
    public void P32_PromocionNueva_SeAplica_SinTocarLaCalculadora()
    {
        var r = CalculadoraConNueva().Calcular(100m, new ContextoDescuento(CategoriaCliente.Normal, 3));
        Assert.Equal("TRES_O_MAS", r.Politica);
        Assert.Equal(5.00m, r.Monto);
    }

    [Fact]
    public void P32_PromocionNueva_RespetaPrioridad_YNoSeAcumula()
    {
        var calc = CalculadoraConNueva();
        // 10 unidades: MAYORISTA (20) gana a la nueva (15)
        Assert.Equal("MAYORISTA", calc.Calcular(100m, new ContextoDescuento(CategoriaCliente.Normal, 10)).Politica);
        // 1 unidad, cliente normal: ninguna promoción -> NORMAL 0.00
        var sin = calc.Calcular(100m, new ContextoDescuento(CategoriaCliente.Normal, 1));
        Assert.Equal("NORMAL", sin.Politica);
        Assert.Equal(0m, sin.Monto);
        // VIP con 1 unidad sigue siendo 10 %
        Assert.Equal(10m, calc.Calcular(100m, new ContextoDescuento(CategoriaCliente.Vip, 1)).Monto);
    }

    // ---------- P38: LSP (dos proveedores intercambiables, mismo contrato) ----------
    [Theory]
    [InlineData(ProveedorPagoDemo.Legado)]
    [InlineData(ProveedorPagoDemo.Alternativo)]
    public async Task P38_LSP_AmbosProveedores_MismoResultadoContractual_Exito(ProveedorPagoDemo proveedor)
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.Proveedor = proveedor;
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.True(r.Exito, r.Mensaje);
        Assert.False(string.IsNullOrWhiteSpace(r.Valor!.ReferenciaPago));
        Assert.Equal(15m, (await env.PedidoAsync(id)).Total);
        Assert.Equal(19, await env.StockAsync("P03"));
        Assert.Equal(1, await env.ContarPagosAsync());
    }

    [Theory]
    [InlineData(ProveedorPagoDemo.Legado)]
    [InlineData(ProveedorPagoDemo.Alternativo)]
    public async Task P38_LSP_AmbosProveedores_MismoResultadoContractual_Fallo(ProveedorPagoDemo proveedor)
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.Proveedor = proveedor;
        env.Config.ForzarFalloCobro = true;     // el legado rechaza, el alternativo lanza: mismo efecto observable
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.False(r.Exito);
        Assert.Equal(20, await env.StockAsync("P03"));
        Assert.Equal(0, await env.ContarPagosAsync());
    }

    // ---------- P38: ISP (interfaz pequeña, sin operaciones no aplicables) ----------
    [Fact]
    public void P38_ISP_IPasarelaPago_TieneUnaSolaOperacion()
    {
        Assert.Single(typeof(IPasarelaPago).GetMethods());
    }

    // ---------- P38: DIP / dirección de dependencias (referencias de compilación) ----------
    private static string[] Refs(System.Reflection.Assembly a) =>
        a.GetReferencedAssemblies().Select(x => x.Name ?? "").ToArray();

    [Fact]
    public void P38_DIP_Domain_NoReferencia_NingunaCapaNiTecnologia()
    {
        var refs = Refs(typeof(Dinero).Assembly);
        Assert.DoesNotContain(refs, n => n.StartsWith("LogiMarket.Application") || n.StartsWith("LogiMarket.Infrastructure")
            || n.StartsWith("LogiMarket.WinForms") || n.StartsWith("Microsoft.EntityFrameworkCore")
            || n.Contains("Sqlite") || n.Contains("System.Windows.Forms"));
    }

    [Fact]
    public void P38_DIP_Application_SoloDependeDeDomain()
    {
        var refs = Refs(typeof(IPasarelaPago).Assembly);
        Assert.Contains("LogiMarket.Domain", refs);
        Assert.DoesNotContain(refs, n => n.StartsWith("LogiMarket.Infrastructure") || n.StartsWith("LogiMarket.WinForms")
            || n.StartsWith("Microsoft.EntityFrameworkCore") || n.Contains("Sqlite") || n.Contains("System.Windows.Forms"));
    }
}