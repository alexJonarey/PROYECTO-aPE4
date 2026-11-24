// PRUEBAS de Strategy: VIP 10 %, MAYORISTA 15 % (>=10 unidades) con prioridad, NORMAL 0 %, redondeo.
using LogiMarket.Domain.Enums;
using LogiMarket.Domain.Entrega;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class StrategyDescuentoTests
{
    private static readonly IFabricaEntrega Estandar = new FabricaEntregaEstandar();

    [Fact]
    public void Vip_KitTeletrabajo_Total59()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["KIT_TELETRABAJO"], 1);
        Assert.Equal(60m, p.Subtotal); Assert.Equal(6m, p.Descuento); Assert.Equal(5m, p.Tarifa); Assert.Equal(59m, p.Total);
        Assert.Equal("VIP", p.PoliticaDescuento);
    }

    [Fact]
    public void Normal_SinDescuento_Total45()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Luis", CategoriaCliente.Normal), ConstructorDatos.CatalogoGuia()["P01"], 2);
        Assert.Equal(0m, p.Descuento); Assert.Equal(45m, p.Total);
    }

    [Fact]
    public void Mayorista_DiezUnidades_15PorCiento()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Carmen", CategoriaCliente.Normal), ConstructorDatos.CatalogoGuia()["P03"], 10, Estandar);
        Assert.Equal(100m, p.Subtotal); Assert.Equal(15m, p.Descuento); Assert.Equal(90m, p.Total);
    }

    [Fact]
    public void Mayorista_GanaAVipSiCoinciden_NoSeAcumulan()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["P03"], 10);
        Assert.Equal("MAYORISTA", p.PoliticaDescuento);
        Assert.Equal(15m, p.Descuento);
    }

    [Fact]
    public void Redondeo_AwayFromZero()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["P03"], 1);
        Assert.Equal(1.00m, p.Descuento);
       Assert.Equal(0.13m, Domain.Common.Dinero.Redondear(0.125m));
    }
}
