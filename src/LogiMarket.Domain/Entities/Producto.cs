// ROL: entidad Producto (catálogo actual). Invariantes: SKU obligatorio, precio > 0, peso >= 0, stock >= 0.
// CONCURRENCIA: la propiedad Version (Guid) se renueva en cada cambio y EF Core la usa como token de
// concurrencia optimista; así dos cobros simultáneos no pueden sobrevender el mismo SKU.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Entities;

public class Producto
{
    public Guid Id { get; private set; }
    public string Sku { get; private set; } = "";
    public string Nombre { get; private set; } = "";
    public string Categoria { get; private set; } = "";
    public string Descripcion { get; private set; } = "";
    public decimal Precio { get; private set; }
    public decimal Peso { get; private set; }
    public int Stock { get; private set; }
    public Guid Version { get; private set; }

    private Producto() { }

    public Producto(string sku, string nombre, string categoria, string descripcion, decimal precio, decimal peso, int stock)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new ReglaNegocioException("El SKU es obligatorio.");
        if (stock < 0) throw new ReglaNegocioException("El stock no puede ser negativo.");
        Id = Guid.NewGuid();
        Sku = sku.Trim().ToUpperInvariant();
        Stock = stock;
        Actualizar(nombre, categoria, descripcion, precio, peso);
    }

    public void Actualizar(string nombre, string categoria, string descripcion, decimal precio, decimal peso)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ReglaNegocioException("El nombre del producto es obligatorio.");
        if (precio <= 0) throw new ReglaNegocioException("El precio debe ser mayor que cero.");
        if (peso < 0) throw new ReglaNegocioException("El peso no puede ser negativo.");
        Nombre = nombre.Trim();
        Categoria = (categoria ?? "").Trim();
        Descripcion = (descripcion ?? "").Trim();
        Precio = Dinero.Redondear(precio);
        Peso = peso;
        Version = Guid.NewGuid();
    }

    public void EstablecerStock(int stock)
    {
        if (stock < 0) throw new ReglaNegocioException("El stock no puede ser negativo.");
        Stock = stock;
        Version = Guid.NewGuid();
    }

    public void DescontarStock(int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad a descontar debe ser positiva.");
        if (Stock < cantidad)
            throw new ReglaNegocioException($"Stock insuficiente de {Sku}: requerido {cantidad}, disponible {Stock}.");
        Stock -= cantidad;
        Version = Guid.NewGuid();
    }

    public void ReintegrarStock(int cantidad)
    {
        if (cantidad <= 0) throw new ReglaNegocioException("La cantidad a reintegrar debe ser positiva.");
        Stock += cantidad;
        Version = Guid.NewGuid();
    }
}
