// ROL: pantalla 03 "Catálogo y kits". CRUD de productos y kits. La grilla usa el FLYWEIGHT: los metadatos
// de cada SKU (nombre, categoría, descripción) son objetos compartidos; stock y precio son datos por fila.
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class CatalogoVista : VistaBase
{
    private readonly CatalogoVisualFlyweightFactory _flyweight;
    private readonly DataGridView _grilla = FabricaControles.Grilla();
    private readonly DataGridView _grillaKits = FabricaControles.Grilla();
    private readonly TextBox _sku = FabricaControles.Caja(80, "SKU"), _nombre = FabricaControles.Caja(130, "Nombre"),
        _categoria = FabricaControles.Caja(90, "Categoría"), _descripcion = FabricaControles.Caja(150, "Descripción"),
        _precio = FabricaControles.Caja(60, "Precio"), _peso = FabricaControles.Caja(50, "Peso"), _stock = FabricaControles.Caja(50, "Stock"),
        _buscar = FabricaControles.Caja(110, "Buscar"), _kitSku = FabricaControles.Caja(120, "SKU del kit"),
        _kitComp = FabricaControles.Caja(240, "Componentes");
    private readonly List<Button> _acciones = new();
    private IReadOnlyList<Producto> _productos = Array.Empty<Producto>();

    public CatalogoVista(ContextoVista contexto, CatalogoVisualFlyweightFactory flyweight) : base(contexto)
    {
        _flyweight = flyweight;
        _grilla.SelectionChanged += (_, _) => CargarSeleccion();
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }

        var buscar = FabricaControles.Boton("Buscar", async (_, _) => await EjecutarSeguroAsync(() => CargarAsync(EventoVista.CatalogoCambio)));
        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("SKU"), _sku, FabricaControles.Etiqueta("Nombre"), _nombre,
            FabricaControles.Etiqueta("Categoría"), _categoria, FabricaControles.Etiqueta("Descripción"), _descripcion,
            FabricaControles.Etiqueta("Precio"), _precio, FabricaControles.Etiqueta("Peso"), _peso, FabricaControles.Etiqueta("Stock inicial"), _stock);
        var fila2 = FabricaControles.Fila(B("Crear producto", CrearAsync), B("Actualizar", ActualizarAsync), B("Eliminar", EliminarAsync),
            FabricaControles.Etiqueta("Buscar:"), _buscar, buscar);
        var fila3 = FabricaControles.Fila(FabricaControles.Etiqueta("Kit SKU"), _kitSku,
            FabricaControles.Etiqueta("Componentes (SKU:cant, ...)"), _kitComp,
            B("Crear kit", CrearKitAsync), B("Actualizar componentes del kit", ActualizarKitAsync));
        Controls.Add(FabricaControles.Apilar((fila1, false), (fila2, false), (_grilla, true), (fila3, false), (_grillaKits, true)));
    }

    public override string Nombre => "Catalogo";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.CatalogoCambio, EventoVista.PedidoConfirmado, EventoVista.DevolucionProcesada
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var filtro = _buscar.Text;
        var (productos, kits) = await Ejecutor.EjecutarAsync(async sp =>
        {
            var s = sp.GetRequiredService<CatalogoServicio>();
            return (await s.ListarProductosAsync(filtro), await s.ListarKitsAsync());
        });
        _productos = productos;
        var filas = productos.Select(p => new FilaCatalogoVista(_flyweight.Obtener(p.Sku, p.Nombre, p.Categoria, p.Descripcion), p.Stock, 0, p.Precio));
        FabricaControles.Enlazar(_grilla, filas);
        FabricaControles.Enlazar(_grillaKits, kits.Select(k => new
        {
            k.Sku, k.Nombre, Componentes = k.Componentes.Count, Detalle = string.Join(", ", k.Componentes.Select(c => $"{(c.ProductoId.HasValue ? "producto" : "kit")} x{c.Cantidad}"))
        }));
        var admin = Puede(Permiso.GestionarCatalogo);
        foreach (var b in _acciones) b.Enabled = admin;   // la seguridad real está en Application
    }

    private void CargarSeleccion()
    {
        if (_grilla.CurrentRow?.DataBoundItem is not FilaCatalogoVista f) return;
        var p = _productos.FirstOrDefault(x => x.Sku == f.Sku);
        _sku.Text = f.Sku; _nombre.Text = f.Nombre; _categoria.Text = f.Categoria; _descripcion.Text = f.Metadatos.Descripcion;
        _precio.Text = f.PrecioVenta.ToString("0.00"); _peso.Text = p?.Peso.ToString("0.00") ?? ""; _stock.Text = f.Stock.ToString();
    }

    private async Task CrearAsync()
    {
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<CatalogoServicio>().CrearProductoAsync(
            _sku.Text, _nombre.Text, _categoria.Text, _descripcion.Text, FabricaControles.LeerDecimal(_precio),
            FabricaControles.LeerDecimal(_peso), FabricaControles.LeerEntero(_stock)));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.CatalogoCambio);
        await CargarAsync(EventoVista.CatalogoCambio);
    }

    private async Task ActualizarAsync()
    {
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<CatalogoServicio>().ActualizarProductoAsync(
            _sku.Text, _nombre.Text, _categoria.Text, _descripcion.Text, FabricaControles.LeerDecimal(_precio), FabricaControles.LeerDecimal(_peso)));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.CatalogoCambio);
        await CargarAsync(EventoVista.CatalogoCambio);
    }

    private async Task EliminarAsync()
    {
        if (!FabricaControles.Confirmar($"¿Eliminar definitivamente el producto {_sku.Text}?")) return;
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<CatalogoServicio>().EliminarProductoAsync(_sku.Text));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.CatalogoCambio);
        await CargarAsync(EventoVista.CatalogoCambio);
    }

    private IEnumerable<(string Sku, int Cantidad)> LeerComponentes() =>
        _kitComp.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x =>
        {
            var partes = x.Split(':', StringSplitOptions.TrimEntries);
            return (partes[0], partes.Length > 1 ? int.Parse(partes[1]) : 1);
        });

    private async Task CrearKitAsync()
    {
        var comps = LeerComponentes().ToList();
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<CatalogoServicio>().CrearKitAsync(_kitSku.Text, _kitSku.Text, "Kit definido por el usuario", comps));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.CatalogoCambio);
        await CargarAsync(EventoVista.CatalogoCambio);
    }

    private async Task ActualizarKitAsync()
    {
        var comps = LeerComponentes().ToList();
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<CatalogoServicio>().ActualizarKitAsync(_kitSku.Text, comps));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.CatalogoCambio);
        await CargarAsync(EventoVista.CatalogoCambio);
    }
}
