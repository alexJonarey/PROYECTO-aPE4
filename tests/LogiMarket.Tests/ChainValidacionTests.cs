// PRUEBAS de Chain of Responsibility: el primer error corta la cadena y el orden es observable.
using LogiMarket.Application.Validacion;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Tests;

public class ChainValidacionTests
{
    private static readonly PipelineValidacionPedido Pipeline = new();
    private static readonly Cliente Ana = new("Ana", "a@x", "1", CategoriaCliente.Vip);
    private static IReadOnlyDictionary<string, int> D(params (string, int)[] x) => x.ToDictionary(a => a.Item1, a => a.Item2);

    [Fact]
    public void SinCliente_FallaPrimeroEnCliente_AunqueFalteStock()
    {
        var r = Pipeline.Validar(new ContextoValidacion(null, D(("P02", 6)), D(("P02", 5)), true));
        Assert.False(r.Valido); Assert.Equal("ClienteActivo", r.Eslabon);
    }

    [Fact]
    public void ConCliente_FallaEnStock_ConMensajeDetallado()
    {
        var r = Pipeline.Validar(new ContextoValidacion(Ana, D(("P02", 6)), D(("P02", 5)), true));
        Assert.Equal("Stock", r.Eslabon);
        Assert.Contains("requerido 6, disponible 5", r.Mensaje);
    }

    [Fact]
    public void SinLineas_FallaEnLineas() =>
        Assert.Equal("LineasCantidades", Pipeline.Validar(new ContextoValidacion(Ana, D(), D(), true)).Eslabon);

    [Fact]
    public void ClienteInactivo_Rechaza()
    {
        var c = new Cliente("Zoe", "z@x", "1", CategoriaCliente.Normal); c.Desactivar();
        Assert.Equal("ClienteActivo", Pipeline.Validar(new ContextoValidacion(c, D(("P01", 1)), D(("P01", 5)), true)).Eslabon);
    }

    [Fact]
    public void UsuarioNoAutorizado_RechazaAlFinal() =>
        Assert.Equal("CondicionesConfirmacion", Pipeline.Validar(new ContextoValidacion(Ana, D(("P01", 1)), D(("P01", 5)), false)).Eslabon);

    [Fact]
    public void TodoCorrecto_Pasa() =>
        Assert.True(Pipeline.Validar(new ContextoValidacion(Ana, D(("P01", 1)), D(("P01", 5)), true)).Valido);
}
