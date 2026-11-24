// PRUEBAS de Template Method (dominio): plazos, "sin uso", reembolso sin tarifa y devolución única.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Devoluciones;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class TemplateDevolucionDominioTests
{
    private static Domain.Entities.Pedido Entregado() =>
        ConstructorDatos.PedidoEntregado(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["KIT_TELETRABAJO"], 1);

    [Fact]
    public void Defecto_Dia20_Acepta_ReembolsoSinTarifa54()
    {
        var p = Entregado();
        var r = new ProcesoDevolucionDefecto().Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Defecto, false, ConstructorDatos.T0.AddDays(20)));
        Assert.Equal(54m, r.Reembolso);
        Assert.Equal(new[] { "P01", "P02", "P03" }, r.ReintegroStock.Keys.OrderBy(k => k));
        Assert.True(p.EstaDevuelto);
    }

    [Fact]
    public void Arrepentimiento_Dia10_Rechaza_SinEfectos()
    {
        var p = Entregado();
        Assert.Throws<ReglaNegocioException>(() => new ProcesoDevolucionArrepentimiento().Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Arrepentimiento, true, ConstructorDatos.T0.AddDays(10))));
        Assert.False(p.EstaDevuelto);
    }

    [Fact]
    public void Arrepentimiento_ExigeProductoSinUso()
    {
        var p = Entregado();
        Assert.Throws<ReglaNegocioException>(() => new ProcesoDevolucionArrepentimiento().Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Arrepentimiento, false, ConstructorDatos.T0.AddDays(2))));
    }

    [Fact]
    public void SegundaDevolucion_Rechaza()
    {
        var p = Entregado();
        var proceso = new ProcesoDevolucionDefecto();
        proceso.Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Defecto, false, ConstructorDatos.T0.AddDays(1)));
        Assert.Throws<ReglaNegocioException>(() => proceso.Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Defecto, false, ConstructorDatos.T0.AddDays(2))));
    }

    [Fact]
    public void PedidoNoEntregado_Rechaza()
    {
        var p = ConstructorDatos.Pedido(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["P01"], 1);
        Assert.Throws<ReglaNegocioException>(() => new ProcesoDevolucionDefecto().Procesar(p, new SolicitudDevolucion(MotivoDevolucion.Defecto, false, ConstructorDatos.T0)));
    }
}
