// PATRÓN: Composite (estructural) — componente común.
// POR QUÉ: un producto simple y un kit (que puede contener otros kits) se tratan con la MISMA interfaz:
// precio, peso y recorrido recursivo se calculan sin preguntar "¿es kit o producto?" en los clientes.
using LogiMarket.Domain.Catalogo.Iteracion;
using LogiMarket.Domain.Catalogo.Visitantes;

namespace LogiMarket.Domain.Catalogo;

public interface IElementoCatalogo
{
    string Sku { get; }
    string Nombre { get; }
    string Categoria { get; }
    string Descripcion { get; }
    decimal Precio { get; }
    decimal Peso { get; }
    bool EsKit { get; }

    /// <summary>Visitor: permite añadir reportes sin tocar las clases del catálogo.</summary>
    void Aceptar(IVisitanteCatalogo visitante);

    /// <summary>Iterator: recorre los componentes físicos sin exponer la colección interna.</summary>
    IIteradorComponentes CrearIterador();

    /// <summary>True si este elemento contiene (directa o indirectamente) al otro. Sirve para detectar ciclos.</summary>
    bool Contiene(IElementoCatalogo otro);
}
