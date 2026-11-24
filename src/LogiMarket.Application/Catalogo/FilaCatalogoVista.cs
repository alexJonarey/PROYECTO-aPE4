// PATRÓN: Flyweight — objeto contexto por fila: referencia los metadatos compartidos y guarda solo
// los datos externos (stock, cantidad, precio de venta). Las propiedades planas sirven al DataGridView.
namespace LogiMarket.Application.Catalogo;

public sealed class FilaCatalogoVista
{
    public FilaCatalogoVista(MetadatosSku metadatos, int stock, int cantidad, decimal precioVenta)
    {
        Metadatos = metadatos; Stock = stock; Cantidad = cantidad; PrecioVenta = precioVenta;
    }

    public MetadatosSku Metadatos { get; }
    public string Sku => Metadatos.Sku;
    public string Nombre => Metadatos.Nombre;
    public string Categoria => Metadatos.Categoria;
    public int Stock { get; }
    public int Cantidad { get; }
    public decimal PrecioVenta { get; }
}
