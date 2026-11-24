// PRUEBAS de State: transiciones válidas y rechazos (despachar sin pagar, cancelar pagado, repetir estado, editar).
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;

namespace LogiMarket.Tests;

public class StatePedidoTests
{
    private static Domain.Entities.Pedido Nuevo() =>
        ConstructorDatos.Pedido(ConstructorDatos.Cliente("Ana", CategoriaCliente.Vip), ConstructorDatos.CatalogoGuia()["P01"], 1);

    [Fact]
    public void FlujoCompleto_RegistraHistorial()
    {
        var p = Nuevo();
        p.Validar(ConstructorDatos.T0, "u"); p.MarcarPagado(ConstructorDatos.T0, "u");
        p.Despachar(ConstructorDatos.T0, "u"); p.Entregar(ConstructorDatos.T0, "u");
        Assert.Equal(EstadoPedido.Entregado, p.Estado);
        Assert.Equal(5, p.Historial.Count);
        Assert.NotNull(p.FechaEntrega);
    }

    [Fact]
    public void Despachar_SinPagar_Rechaza()
    {
        var p = Nuevo();
        Assert.Throws<ReglaNegocioException>(() => p.Despachar(ConstructorDatos.T0, "u"));
        Assert.Equal(EstadoPedido.Borrador, p.Estado);
    }

    [Fact]
    public void Cancelar_PedidoPagado_Rechaza_YPermiteBorrador()
    {
        var p = Nuevo();
        p.Validar(ConstructorDatos.T0, "u"); p.MarcarPagado(ConstructorDatos.T0, "u");
        Assert.Throws<ReglaNegocioException>(() => p.Cancelar(ConstructorDatos.T0, "u"));
        var q = Nuevo(); q.Cancelar(ConstructorDatos.T0, "u");
        Assert.Equal(EstadoPedido.Cancelado, q.Estado);
    }

    [Fact]
    public void RepetirEstado_Y_EditarTrasValidar_Rechazan()
    {
        var p = Nuevo(); p.Validar(ConstructorDatos.T0, "u");
        Assert.Throws<ReglaNegocioException>(() => p.Validar(ConstructorDatos.T0, "u"));
        Assert.Throws<ReglaNegocioException>(() => p.ReemplazarLineas(p.Lineas, ConstructorDatos.Cotizador().Cotizar(p.Lineas, CategoriaCliente.Normal, new Domain.Entrega.FabricaEntregaEstandar())));
    }
}
