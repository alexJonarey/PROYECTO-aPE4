// ROL: fila de composición de un Kit. Referencia un Producto O un Kit hijo mediante FK reales
// (ProductoId / KitHijoId). Permite kits anidados; los ciclos se detectan con el Composite.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Entities;

public class KitComponente
{
    public Guid Id { get; private set; }
    public Guid KitId { get; private set; }
    public Guid? ProductoId { get; private set; }
    public Guid? KitHijoId { get; private set; }
    public int Cantidad { get; private set; }

    private KitComponente() { }

    internal KitComponente(Guid kitId, Guid? productoId, Guid? kitHijoId, int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad de un componente debe ser positiva.");
        if ((productoId is null) == (kitHijoId is null))
            throw new ReglaNegocioException("Un componente debe ser un producto o un kit (exactamente uno).");
        Id = Guid.NewGuid();
        KitId = kitId;
        ProductoId = productoId;
        KitHijoId = kitHijoId;
        Cantidad = cantidad;
    }
}
