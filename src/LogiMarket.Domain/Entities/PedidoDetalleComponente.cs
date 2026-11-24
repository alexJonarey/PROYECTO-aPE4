// ROL: INSTANTÁNEA (snapshot) de un componente físico vendido: SKU, cantidad por unidad y precio en el
// momento de la venta. Cambios posteriores en el catálogo no alteran pedidos ya registrados.
namespace LogiMarket.Domain.Entities;

public class PedidoDetalleComponente
{
    public Guid Id { get; private set; }
    public Guid DetalleId { get; private set; }
    public string Sku { get; private set; } = "";
    public string Nombre { get; private set; } = "";
    public int CantidadPorUnidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }

    private PedidoDetalleComponente() { }

    internal PedidoDetalleComponente(Guid detalleId, string sku, string nombre, int cantidadPorUnidad, decimal precioUnitario)
    {
        Id = Guid.NewGuid();
        DetalleId = detalleId;
        Sku = sku;
        Nombre = nombre;
        CantidadPorUnidad = cantidadPorUnidad;
        PrecioUnitario = precioUnitario;
    }
}
