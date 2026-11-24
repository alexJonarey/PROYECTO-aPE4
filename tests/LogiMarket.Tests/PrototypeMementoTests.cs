// PRUEBAS de Prototype (copia profunda) y Memento (deshacer/rehacer, límite de 5, bloqueo al confirmar).
using LogiMarket.Domain.Borrador;
using LogiMarket.Domain.Common;

namespace LogiMarket.Tests;

public class PrototypeMementoTests
{
    private static PedidoBorrador ConKit()
    {
        var b = new PedidoBorrador();
        b.AgregarLinea(new LineaBorrador("KIT_TELETRABAJO", "Kit", 1, true, new[] { new LineaBorrador("P01", "Mouse", 1, false) }));
        return b;
    }

    [Fact]
    public void Clonar_EsProfundo_ModificarCopiaNoAfectaOriginal()
    {
        var original = ConKit();
        var copia = original.Clonar();
        copia.CambiarCantidad("KIT_TELETRABAJO", 5);
        Assert.Equal(1, original.Lineas[0].Cantidad);
        Assert.NotSame(original.Lineas[0], copia.Lineas[0]);
        Assert.NotSame(original.Lineas[0].Subcomponentes[0], copia.Lineas[0].Subcomponentes[0]);
        Assert.Equal("P01", copia.Lineas[0].Subcomponentes[0].Sku);
    }

    [Fact]
    public void TresEdiciones_DosDeshacer_UnRehacer()
    {
        var b = new PedidoBorrador(); var h = new HistorialBorrador();
        foreach (var sku in new[] { "A", "B", "C" }) { h.Registrar(b); b.AgregarLinea(new LineaBorrador(sku, sku, 1, false)); }
        Assert.True(h.Deshacer(b)); Assert.True(h.Deshacer(b));
        Assert.Equal(new[] { "A" }, b.Lineas.Select(l => l.Sku));
        Assert.True(h.Rehacer(b));
        Assert.Equal(new[] { "A", "B" }, b.Lineas.Select(l => l.Sku));
    }

    [Fact]
    public void Historial_MantieneMaximo5Estados()
    {
        var b = new PedidoBorrador(); var h = new HistorialBorrador();
        for (int i = 0; i < 8; i++) { h.Registrar(b); b.AgregarLinea(new LineaBorrador($"S{i}", "x", 1, false)); }
        int deshechos = 0;
        while (h.Deshacer(b)) deshechos++;
        Assert.Equal(HistorialBorrador.Capacidad, deshechos);
    }

    [Fact]
    public void Memento_NoComparteReferenciasConElBorrador()
    {
        var b = ConKit(); var h = new HistorialBorrador();
        h.Registrar(b);
        b.CambiarCantidad("KIT_TELETRABAJO", 9);
        h.Deshacer(b);
        Assert.Equal(1, b.Lineas[0].Cantidad);
    }

    [Fact]
    public void Bloquear_ImpideDeshacerTrasConfirmar()
    {
        var b = ConKit(); var h = new HistorialBorrador();
        h.Registrar(b); h.Bloquear();
        Assert.False(h.PuedeDeshacer);
        Assert.Throws<ReglaNegocioException>(() => h.Registrar(b));
        h.Reiniciar();
        Assert.False(h.PuedeDeshacer);
    }
}
