// ROL: entidad persistente de un Kit (lista de componentes). El precio NO se guarda: se calcula
// recursivamente con el Composite (KitCompuesto) para que siempre refleje el catálogo vigente.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Entities;

public class Kit
{
    private readonly List<KitComponente> _componentes = new();

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = "";
    public string Nombre { get; private set; } = "";
    public string Descripcion { get; private set; } = "";
    public IReadOnlyCollection<KitComponente> Componentes => _componentes;

    private Kit() { }

    public Kit(string sku, string nombre, string descripcion)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new ReglaNegocioException("El SKU del kit es obligatorio.");
        if (string.IsNullOrWhiteSpace(nombre)) throw new ReglaNegocioException("El nombre del kit es obligatorio.");
        Id = Guid.NewGuid();
        Sku = sku.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        Descripcion = (descripcion ?? "").Trim();
    }

    public void AgregarProducto(Guid productoId, int cantidad) => _componentes.Add(new KitComponente(Id, productoId, null, cantidad));

    public void AgregarKit(Guid kitHijoId, int cantidad)
    {
        if (kitHijoId == Id) throw new ReglaNegocioException("Un kit no puede contenerse a sí mismo.");
        _componentes.Add(new KitComponente(Id, null, kitHijoId, cantidad));
    }

    public void LimpiarComponentes() => _componentes.Clear();
}
