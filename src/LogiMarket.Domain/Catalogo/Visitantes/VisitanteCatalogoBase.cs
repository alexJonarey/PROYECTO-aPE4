// PATRÓN: Visitor — base reutilizable (DRY).
// POR QUÉ: el recorrido anidado y la propagación de cantidades son iguales para todos los visitantes;
// cada visitante concreto solo decide QUÉ acumular en cada hoja.
namespace LogiMarket.Domain.Catalogo.Visitantes;

public abstract class VisitanteCatalogoBase : IVisitanteCatalogo
{
    private int _multiplicador = 1;

    public void VisitarProducto(ProductoSimple producto) => Acumular(producto, _multiplicador);

    public void VisitarKit(KitCompuesto kit)
    {
        foreach (var c in kit.Componentes)
        {
            var previo = _multiplicador;
            _multiplicador *= c.Cantidad;
            c.Elemento.Aceptar(this);
            _multiplicador = previo;
        }
    }

    protected abstract void Acumular(ProductoSimple producto, int cantidad);
}
