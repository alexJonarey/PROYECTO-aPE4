// PATRÓN: Composite — HOJA.
// POR QUÉ: representa un SKU físico; su precio y peso son directos y no tiene hijos.
using LogiMarket.Domain.Catalogo.Iteracion;
using LogiMarket.Domain.Catalogo.Visitantes;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Domain.Catalogo;

public sealed class ProductoSimple : IElementoCatalogo
{
    public ProductoSimple(Producto p)
    {
        Sku = p.Sku; Nombre = p.Nombre; Categoria = p.Categoria; Descripcion = p.Descripcion;
        Precio = p.Precio; Peso = p.Peso;
    }

    public string Sku { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public string Descripcion { get; }
    public decimal Precio { get; }
    public decimal Peso { get; }
    public bool EsKit => false;

    public void Aceptar(IVisitanteCatalogo visitante) => visitante.VisitarProducto(this);
    public IIteradorComponentes CrearIterador() => new IteradorComponentesFisicos(this);
    public bool Contiene(IElementoCatalogo otro) => false;
}
