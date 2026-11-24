// ROL: carga productos y kits de los repositorios y arma el árbol Composite (ArmadorCatalogo, dominio puro).
// Lo reutilizan el carrito, los reportes (Visitor) y la validación de ciclos (DRY).
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Catalogo;

namespace LogiMarket.Application.Catalogo;

public sealed class ConstructorCatalogo
{
    private readonly IProductoRepositorio _productos;
    private readonly IKitRepositorio _kits;

    public ConstructorCatalogo(IProductoRepositorio productos, IKitRepositorio kits)
    {
        _productos = productos; _kits = kits;
    }

    public async Task<IReadOnlyDictionary<string, IElementoCatalogo>> CargarAsync() =>
        ArmadorCatalogo.Construir(await _productos.ListarAsync(), await _kits.ListarAsync());
}
