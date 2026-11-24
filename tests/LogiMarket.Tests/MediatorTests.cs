// PRUEBAS de Mediator con colegas falsos: solo se refrescan los interesados y nunca el emisor.
using LogiMarket.Application.Mediacion;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class MediatorTests
{
    [Fact]
    public async Task Confirmacion_RefrescaInteresados_NoAlEmisor_NiANoInteresados()
    {
        var m = new FormularioPrincipalMediator();
        var cobro = new Colega("cobro", EventoVista.PedidoConfirmado);
        var inventario = new Colega("inv", EventoVista.PedidoConfirmado);
        var clientes = new Colega("cli", EventoVista.ClientesCambio);
        foreach (var c in new[] { cobro, inventario, clientes }) m.Registrar(c);
        await m.NotificarAsync(cobro, EventoVista.PedidoConfirmado);
        Assert.Empty(cobro.Recibidos);
        Assert.Single(inventario.Recibidos);
        Assert.Empty(clientes.Recibidos);
    }

    [Fact]
    public async Task Anular_DejaDeRecibir()
    {
        var m = new FormularioPrincipalMediator();
        var c = new Colega("c", EventoVista.PedidoCambio);
        m.Registrar(c); m.Anular(c);
        await m.NotificarAsync(null, EventoVista.PedidoCambio);
        Assert.Empty(c.Recibidos);
    }
}
