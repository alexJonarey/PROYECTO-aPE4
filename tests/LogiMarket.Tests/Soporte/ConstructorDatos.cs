// ROL: fixtures de DOMINIO puro (sin BD) para las pruebas unitarias de patrones.
using LogiMarket.Domain.Catalogo;
using LogiMarket.Domain.Descuentos;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Enums;
using LogiMarket.Domain.Pedidos;

namespace LogiMarket.Tests.Soporte;

public static class ConstructorDatos
{
    public static readonly DateTime T0 = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    public static Producto Prod(string sku, decimal precio, decimal peso, int stock = 10) =>
        new(sku, "Producto " + sku, "Cat", "Desc", precio, peso, stock);

    public static Dictionary<string, IElementoCatalogo> CatalogoGuia()
    {
        var p01 = Prod("P01", 20m, 0.20m); var p02 = Prod("P02", 30m, 0.70m); var p03 = Prod("P03", 10m, 0.10m);
        var oficina = new Kit("KIT_OFICINA", "Kit Oficina", "");
        oficina.AgregarProducto(p01.Id, 1); oficina.AgregarProducto(p02.Id, 1);
        var tele = new Kit("KIT_TELETRABAJO", "Kit Teletrabajo", "");
        tele.AgregarKit(oficina.Id, 1); tele.AgregarProducto(p03.Id, 1);
        return ArmadorCatalogo.Construir(new[] { p01, p02, p03 }, new[] { oficina, tele });
    }

    public static CotizadorPedido Cotizador() =>
        new(new CalculadoraDescuento(new IPoliticaDescuento[] { new PoliticaSinDescuento(), new PoliticaVip10(), new PoliticaMayorista15() }));

    public static Cliente Cliente(string nombre, CategoriaCliente cat) => new(nombre, nombre.ToLower() + "@x.test", "099", cat);

    public static Pedido Pedido(Cliente c, IElementoCatalogo e, int cantidad, IFabricaEntrega? fabrica = null) =>
        new PedidoBuilder(Cotizador()).ConCliente(c).ConEntrega(fabrica ?? new FabricaEntregaEstandar())
            .AgregarLinea(e, cantidad).ConAuditoria(T0, "prueba").Construir();

    public static Pedido PedidoEntregado(Cliente c, IElementoCatalogo e, int cantidad)
    {
        var p = Pedido(c, e, cantidad);
        p.Validar(T0, "t"); p.MarcarPagado(T0, "t"); p.Despachar(T0, "t"); p.Entregar(T0, "t");
        return p;
    }
}
