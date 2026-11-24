// ROL: casos de uso de catálogo (CRUD de productos y kits, búsqueda). Autoriza en Application y valida
// ciclos de kits con el Composite antes de guardar.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Catalogo;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Catalogo;

public sealed class CatalogoServicio
{
    private readonly IAutorizador _aut;
    private readonly IProductoRepositorio _productos;
    private readonly IKitRepositorio _kits;
    private readonly IUnitOfWork _uow;
    private readonly IRegistradorAuditoria _auditoria;

    public CatalogoServicio(IAutorizador aut, IProductoRepositorio productos, IKitRepositorio kits,
                            IUnitOfWork uow, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _productos = productos; _kits = kits; _uow = uow; _auditoria = auditoria;
    }

    public async Task<IReadOnlyList<Producto>> ListarProductosAsync(string? filtro = null)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _productos.ListarAsync(filtro);
    }

    public async Task<IReadOnlyList<Kit>> ListarKitsAsync()
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _kits.ListarAsync();
    }

    public async Task<Resultado> CrearProductoAsync(string sku, string nombre, string categoria, string descripcion,
                                                    decimal precio, decimal peso, int stock)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarCatalogo);
            if (await _productos.ObtenerPorSkuAsync(sku.Trim().ToUpperInvariant()) is not null)
                return Resultado.Fallo($"Ya existe un producto con SKU {sku}.");
            await _productos.AgregarAsync(new Producto(sku, nombre, categoria, descripcion, precio, peso, stock));
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PRODUCTO_CREADO", sku);
            return Resultado.Ok("Producto creado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
        catch (DuplicadoException) { return Resultado.Fallo($"El SKU {sku} ya existe."); }
    }

    public async Task<Resultado> ActualizarProductoAsync(string sku, string nombre, string categoria, string descripcion,
                                                         decimal precio, decimal peso)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarCatalogo);
            var p = await _productos.ObtenerPorSkuAsync(sku.Trim().ToUpperInvariant());
            if (p is null) return Resultado.Fallo($"No existe el SKU {sku}.");
            p.Actualizar(nombre, categoria, descripcion, precio, peso);   // no altera pedidos ya registrados (snapshot)
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PRODUCTO_ACTUALIZADO", sku);
            return Resultado.Ok("Producto actualizado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
        catch (ConcurrenciaException) { return Resultado.Fallo("El producto fue modificado por otra operación. Reintente."); }
    }

    public async Task<Resultado> EliminarProductoAsync(string sku)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarCatalogo);
            var p = await _productos.ObtenerPorSkuAsync(sku.Trim().ToUpperInvariant());
            if (p is null) return Resultado.Fallo($"No existe el SKU {sku}.");
            _productos.Eliminar(p);
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PRODUCTO_ELIMINADO", sku);
            return Resultado.Ok("Producto eliminado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (Exception ex) when (ex is DuplicadoException or ConcurrenciaException or InvalidOperationException)
        {
            return Resultado.Fallo("No se puede eliminar: el producto está referenciado por kits o pedidos.");
        }
    }

    public Task<Resultado> CrearKitAsync(string sku, string nombre, string descripcion, IEnumerable<(string Sku, int Cantidad)> componentes) =>
        GuardarKitAsync(sku, nombre, descripcion, componentes, esNuevo: true);

    public Task<Resultado> ActualizarKitAsync(string sku, IEnumerable<(string Sku, int Cantidad)> componentes) =>
        GuardarKitAsync(sku, "", "", componentes, esNuevo: false);

    private async Task<Resultado> GuardarKitAsync(string sku, string nombre, string descripcion,
                                                  IEnumerable<(string Sku, int Cantidad)> componentes, bool esNuevo)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarCatalogo);
            sku = sku.Trim().ToUpperInvariant();
            var productos = await _productos.ListarAsync();
            var kits = (await _kits.ListarAsync()).ToList();
            Kit kit;
            if (esNuevo)
            {
                if (kits.Any(k => k.Sku == sku) || productos.Any(p => p.Sku == sku))
                    return Resultado.Fallo($"Ya existe un elemento con SKU {sku}.");
                kit = new Kit(sku, nombre, descripcion);
            }
            else
            {
                kit = kits.FirstOrDefault(k => k.Sku == sku) ?? throw new ReglaNegocioException($"No existe el kit {sku}.");
                kit.LimpiarComponentes();
            }
            var lista = componentes.ToList();
            if (lista.Count == 0) return Resultado.Fallo("El kit requiere al menos un componente.");
            foreach (var (csku, cant) in lista)
            {
                var codigo = csku.Trim().ToUpperInvariant();
                var prod = productos.FirstOrDefault(p => p.Sku == codigo);
                var hijo = kits.FirstOrDefault(k => k.Sku == codigo);
                if (prod is not null) kit.AgregarProducto(prod.Id, cant);
                else if (hijo is not null) kit.AgregarKit(hijo.Id, cant);
                else return Resultado.Fallo($"No existe el componente {codigo}.");
            }
            // Composite: lanza ReglaNegocioException si hay un ciclo (antes de persistir).
            ArmadorCatalogo.Construir(productos, esNuevo ? kits.Append(kit) : kits);
            if (esNuevo) await _kits.AgregarAsync(kit);
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", esNuevo ? "KIT_CREADO" : "KIT_ACTUALIZADO", sku);
            return Resultado.Ok(esNuevo ? "Kit creado." : "Kit actualizado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
    }
}
