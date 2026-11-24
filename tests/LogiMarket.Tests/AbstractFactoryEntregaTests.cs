// PRUEBAS de Abstract Factory: familias ESTÁNDAR y EXPRÉS coherentes (tarifa, plazo, etiqueta) y registro.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Tests;

public class AbstractFactoryEntregaTests
{
    [Theory]
    [InlineData(TipoEntrega.Estandar, 5.00, 3, "[ESTANDAR]")]
    [InlineData(TipoEntrega.Expres, 12.00, 1, "[EXPRES")]
    public void Familia_ProduceTarifaPlazoYEtiquetaCoherentes(TipoEntrega tipo, double tarifa, int dias, string marca)
    {
        var registro = new RegistroFabricasEntrega(new IFabricaEntrega[] { new FabricaEntregaEstandar(), new FabricaEntregaExpres() });
        var f = registro.Obtener(tipo);
        var plazo = f.CrearCalculadorPlazo();
        Assert.Equal((decimal)tarifa, f.CrearCalculadorTarifa().Calcular());
        Assert.Equal(dias, plazo.Dias);
        Assert.All(new object[] { f.CrearCalculadorTarifa(), plazo, f.CrearConstructorEtiqueta() },
            o => Assert.Equal(tipo, o switch { ICalculadorTarifa t => t.Familia, ICalculadorPlazo p => p.Familia, IConstructorEtiqueta e => e.Familia, _ => throw new Exception() }));
        Assert.StartsWith(marca, f.CrearConstructorEtiqueta().Construir("G1", "Ana", DateTime.UtcNow));
    }

    [Fact]
    public void Registro_FamiliaInexistente_Falla()
    {
        var registro = new RegistroFabricasEntrega(new IFabricaEntrega[] { new FabricaEntregaEstandar() });
        Assert.Throws<ReglaNegocioException>(() => registro.Obtener(TipoEntrega.Expres));
    }
}
