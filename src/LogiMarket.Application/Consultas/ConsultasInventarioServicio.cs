// PATRÓN: CQRS básico — consultas de inventario: existencias y movimientos (kardex).
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Consultas;

public sealed class ConsultasInventarioServicio
{
    private readonly IAutorizador _aut;
    private readonly IProductoRepositorio _productos;
    private readonly IMovimientoRepositorio _movimientos;

    public ConsultasInventarioServicio(IAutorizador aut, IProductoRepositorio productos, IMovimientoRepositorio movimientos)
    {
        _aut = aut; _productos = productos; _movimientos = movimientos;
    }

    public async Task<IReadOnlyList<Producto>> ExistenciasAsync()
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _productos.ListarAsync();
    }

    public async Task<IReadOnlyList<MovimientoInventario>> MovimientosAsync(string? sku = null)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _movimientos.ListarAsync(sku);
    }
}
