// PRUEBAS de Composite, Iterator y Visitor sobre el catálogo de la guía (P-01, P-12..P-14 de la matriz).
using LogiMarket.Domain.Catalogo;
using LogiMarket.Domain.Catalogo.Visitantes;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class CompositeIteratorVisitorTests
{
    [Fact]
    public void Composite_KitTeletrabajo_PrecioRecursivo60()
    {
        var kit = ConstructorDatos.CatalogoGuia()["KIT_TELETRABAJO"];
        Assert.Equal(60.00m, kit.Precio);
        Assert.Equal(1.00m, kit.Peso);
    }

    [Fact]
    public void Iterator_DevuelveP01P02P03ConCantidades()
    {
        var it = ConstructorDatos.CatalogoGuia()["KIT_TELETRABAJO"].CrearIterador();
        var lista = new List<ComponenteFisico>();
        while (it.HaySiguiente) lista.Add(it.Siguiente());
        Assert.Equal(new[] { "P01", "P02", "P03" }, lista.Select(c => c.Sku));
        Assert.All(lista, c => Assert.Equal(1, c.Cantidad));
        Assert.Throws<InvalidOperationException>(() => it.Siguiente());
    }

    [Fact]
    public void Iterator_PropagaCantidadesAnidadas()
    {
        var p = ConstructorDatos.Prod("A", 1m, 0.1m);
        var interno = new KitCompuesto("K1", "K1", ""); interno.Agregar(new ProductoSimple(p), 2);
        var externo = new KitCompuesto("K2", "K2", ""); externo.Agregar(interno, 3);
        var it = externo.CrearIterador();
        Assert.Equal(6, it.Siguiente().Cantidad);
    }

    [Fact]
    public void Visitor_DesgloseYPesoLogistico()
    {
        var kit = ConstructorDatos.CatalogoGuia()["KIT_TELETRABAJO"];
        var d = new DesgloseFisicoVisitante(); var p = new PesoLogisticoVisitante();
        kit.Aceptar(d); kit.Aceptar(p);
        Assert.Equal(3, d.Desglose.Count);
        Assert.Equal(1, d.Desglose["P02"]);
        Assert.Equal(1.00m, p.PesoTotal);
    }

    [Fact]
    public void Composite_RechazaReferenciaCircular()
    {
        var a = new Kit("KA", "A", ""); var b = new Kit("KB", "B", "");
        a.AgregarKit(b.Id, 1); b.AgregarKit(a.Id, 1);
        var ex = Assert.Throws<ReglaNegocioException>(() => ArmadorCatalogo.Construir(Array.Empty<Producto>(), new[] { a, b }));
        Assert.Contains("circular", ex.Message);
    }
}
