// ROL: línea de pedido (producto simple o kit). Se construye SOLO desde un IElementoCatalogo (Composite)
// recorriendo sus componentes físicos con el Iterator; así guarda la instantánea de precios y composición.
using LogiMarket.Domain.Catalogo;
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Entities;

public class PedidoDetalle
{
    private readonly List<PedidoDetalleComponente> _componentes = new();

    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string Sku { get; private set; } = "";
    public string Nombre { get; private set; } = "";
    public bool EsKit { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public IReadOnlyCollection<PedidoDetalleComponente> Componentes => _componentes;

    public decimal Subtotal => Dinero.Redondear(PrecioUnitario * Cantidad);
    public int UnidadesFisicas => Cantidad * _componentes.Sum(c => c.CantidadPorUnidad);

    private PedidoDetalle() { }

    public static PedidoDetalle Desde(IElementoCatalogo elemento, int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad debe ser mayor que cero.");
        var detalle = new PedidoDetalle
        {
            Id = Guid.NewGuid(),
            Sku = elemento.Sku,
            Nombre = elemento.Nombre,
            EsKit = elemento.EsKit,
            Cantidad = cantidad
        };
        var iterador = elemento.CrearIterador();
        decimal precio = 0m;
        while (iterador.HaySiguiente)
        {
            var c = iterador.Siguiente();
            detalle._componentes.Add(new PedidoDetalleComponente(detalle.Id, c.Sku, c.Nombre, c.Cantidad, c.PrecioUnitario));
            precio += c.PrecioUnitario * c.Cantidad;
        }
        detalle.PrecioUnitario = Dinero.Redondear(precio);
        return detalle;
    }

    internal void AsignarPedido(Guid pedidoId) => PedidoId = pedidoId;
}
