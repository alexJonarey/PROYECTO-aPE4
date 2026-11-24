// ROL: servicio de dominio que ARMA el árbol Composite a partir de las entidades persistidas
// (productos y kits). Es puro (sin BD). Si hay un ciclo lanza ReglaNegocioException.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Domain.Catalogo;

public static class ArmadorCatalogo
{
    public static Dictionary<string, IElementoCatalogo> Construir(IEnumerable<Producto> productos, IEnumerable<Kit> kits)
    {
        var porId = new Dictionary<Guid, IElementoCatalogo>();
        var porSku = new Dictionary<string, IElementoCatalogo>();
        foreach (var p in productos)
        {
            var hoja = new ProductoSimple(p);
            porId[p.Id] = hoja; porSku[p.Sku] = hoja;
        }
        var listaKits = kits.ToList();
        var compuestos = new Dictionary<Guid, KitCompuesto>();
        foreach (var k in listaKits)
        {
            var kc = new KitCompuesto(k.Sku, k.Nombre, k.Descripcion);
            compuestos[k.Id] = kc; porId[k.Id] = kc; porSku[k.Sku] = kc;
        }
        foreach (var k in listaKits)
            foreach (var c in k.Componentes)
            {
                var hijoId = c.ProductoId ?? c.KitHijoId!.Value;
                if (!porId.TryGetValue(hijoId, out var hijo))
                    throw new ReglaNegocioException($"El kit {k.Sku} referencia un componente inexistente.");
                compuestos[k.Id].Agregar(hijo, c.Cantidad);
            }
        return porSku;
    }
}
