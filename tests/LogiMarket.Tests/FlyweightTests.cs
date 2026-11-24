// PRUEBAS de Flyweight: 1.000 filas comparten solo 5 instancias de metadatos.
using LogiMarket.Application.Catalogo;

namespace LogiMarket.Tests;

public class FlyweightTests
{
    [Fact]
    public void MilFilas_CincoInstanciasCompartidas()
    {
        var f = new CatalogoVisualFlyweightFactory();
        var filas = Enumerable.Range(0, 1000).Select(i => { var s = $"P0{i % 5}"; return new FilaCatalogoVista(f.Obtener(s, "N" + s, "C", "D"), i, 1, 10m); }).ToList();
        Assert.Equal(5, f.InstanciasCompartidas);
        Assert.Same(filas[0].Metadatos, filas[5].Metadatos);
        Assert.NotEqual(filas[0].Stock, filas[5].Stock);   // el estado extrínseco sigue siendo por fila
    }
}
