// ROL: pantalla 05 "Carrito / borrador". Edición del PedidoBorrador con DESHACER/REHACER (Memento, máx. 5),
// plantillas reutilizables (Prototype: clonación profunda) y totales verificables (subtotal, descuento,
// tarifa, total) calculados por Application (Strategy + Abstract Factory), no por el formulario.
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Clientes;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Pedidos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Borrador;
using LogiMarket.Domain.Enums;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class CarritoVista : VistaBase
{
    private PedidoBorrador _borrador = new();
    private readonly HistorialBorrador _historial = new();
    private PedidoBorrador? _plantilla;
    private Guid? _pedidoId;
    private readonly ComboBox _cliente = FabricaControles.Combo(150), _entrega = FabricaControles.Combo(100),
        _elemento = FabricaControles.Combo(210), _borradores = FabricaControles.Combo(200);
    private readonly NumericUpDown _cantidad = FabricaControles.Cantidad();
    private readonly DataGridView _grilla = FabricaControles.Grilla();
    private readonly Label _totales = new() { AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Margin = new Padding(6) };
    private readonly Label _estado = new() { AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(6) };
    private readonly List<Control> _acciones = new();

    public CarritoVista(ContextoVista contexto) : base(contexto)
    {
        _entrega.Items.AddRange(new object[] { new ItemCombo("ESTÁNDAR (USD 5.00 / 3 días)", TipoEntrega.Estandar), new ItemCombo("EXPRÉS (USD 12.00 / 1 día)", TipoEntrega.Expres) });
        _entrega.SelectedIndex = 0;
        _cliente.SelectionChangeCommitted += async (_, _) => await EjecutarSeguroAsync(async () =>
        {
            Preparar();
            _borrador.SeleccionarCliente((Guid?)(_cliente.SelectedItem as ItemCombo)?.Valor);
            await ActualizarAsync();
        });
        _entrega.SelectionChangeCommitted += async (_, _) => await EjecutarSeguroAsync(async () =>
        {
            Preparar();
            _borrador.DefinirEntrega((TipoEntrega)((ItemCombo)_entrega.SelectedItem!).Valor!);
            await ActualizarAsync();
        });
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }

        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("Cliente"), _cliente, FabricaControles.Etiqueta("Entrega"), _entrega,
            FabricaControles.Etiqueta("Producto / kit"), _elemento, FabricaControles.Etiqueta("Cant."), _cantidad,
            B("Agregar", AgregarAsync), B("Cambiar cantidad", CambiarCantidadAsync), B("Quitar línea", QuitarAsync));
        var fila2 = FabricaControles.Fila(B("Deshacer", DeshacerAsync), B("Rehacer", RehacerAsync), B("Guardar borrador", GuardarAsync),
            B("Nuevo (descartar)", NuevoAsync), B("Guardar como plantilla", PlantillaGuardarAsync), B("Aplicar plantilla (clon)", PlantillaAplicarAsync));
        var fila3 = FabricaControles.Fila(FabricaControles.Etiqueta("Borradores guardados"), _borradores, B("Cargar borrador", CargarGuardadoAsync));
        Controls.Add(FabricaControles.Apilar((fila1, false), (fila2, false), (fila3, false), (_grilla, true), (_totales, false), (_estado, false)));
    }

    public override string Nombre => "Carrito";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.CatalogoCambio, EventoVista.ClientesCambio, EventoVista.PedidoCambio, EventoVista.PedidoConfirmado
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        if (evento == EventoVista.PedidoConfirmado && _pedidoId != null)
        {
            _historial.Bloquear();   // un pedido confirmado no se puede "deshacer"
            _borrador = new PedidoBorrador();
            _pedidoId = null;
        }
        var (clientes, productos, kits, drafts) = await Ejecutor.EjecutarAsync(async sp =>
            (await sp.GetRequiredService<ClienteServicio>().ListarAsync(),
             await sp.GetRequiredService<CatalogoServicio>().ListarProductosAsync(),
             await sp.GetRequiredService<CatalogoServicio>().ListarKitsAsync(),
             await sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync("ESTADO = BORRADOR")));
        Rellenar(_cliente, clientes.Where(c => c.Activo).Select(c => new ItemCombo($"{c.Nombre} ({c.Categoria.ToString().ToUpperInvariant()})", c.Id)));
        Rellenar(_elemento, productos.Select(p => new ItemCombo($"{p.Sku} - {p.Nombre} (USD {p.Precio:0.00})", p.Sku))
            .Concat(kits.Select(k => new ItemCombo($"{k.Sku} - {k.Nombre} [kit]", k.Sku))));
        Rellenar(_borradores, drafts.Select(d => new ItemCombo($"{d.Numero} - {d.Cliente} (USD {d.Total:0.00})", d.Id)));
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.CrearPedido);
        await ActualizarAsync();
    }

    private static void Rellenar(ComboBox combo, IEnumerable<ItemCombo> items)
    {
        var previo = (combo.SelectedItem as ItemCombo)?.Valor;
        combo.Items.Clear();
        foreach (var i in items) combo.Items.Add(i);
        var idx = combo.Items.Cast<ItemCombo>().ToList().FindIndex(i => Equals(i.Valor, previo));
        combo.SelectedIndex = idx >= 0 ? idx : (combo.Items.Count > 0 ? 0 : -1);
    }

    // Guarda el estado actual ANTES de editar (Memento) y reabre el historial si estaba bloqueado.
    private void Preparar()
    {
        if (_historial.Bloqueado) _historial.Reiniciar();
        _historial.Registrar(_borrador);
    }

    private async Task ActualizarAsync()
    {
        FabricaControles.Enlazar(_grilla, _borrador.Lineas.Select(l => new
        {
            l.Sku, l.Nombre, l.Cantidad, Tipo = l.EsKit ? "Kit" : "Producto",
            Contiene = string.Join(", ", l.Subcomponentes.Select(s => $"{s.Sku} x{s.Cantidad}"))
        }));
        if (_borrador.Lineas.Count == 0) _totales.Text = "Subtotal: 0.00   Descuento: 0.00   Entrega: 0.00   TOTAL: 0.00";
        else
        {
            var c = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<PedidoServicio>().CotizarAsync(_borrador));
            _totales.Text = $"Subtotal: {c.Subtotal:0.00}   Descuento ({c.PoliticaDescuento}): {c.Descuento:0.00}   Entrega: {c.Tarifa:0.00}   TOTAL: USD {c.Total:0.00}   ({c.UnidadesFisicas} unidades físicas)";
        }
        _estado.Text = (_pedidoId is null ? "Borrador sin guardar" : "Editando borrador guardado") +
                       $"  |  Deshacer: {(_historial.PuedeDeshacer ? "sí" : "no")}  Rehacer: {(_historial.PuedeRehacer ? "sí" : "no")}";
    }

    private void SincronizarCombos()
    {
        var i = _cliente.Items.Cast<ItemCombo>().ToList().FindIndex(x => Equals(x.Valor, _borrador.ClienteId));
        _cliente.SelectedIndex = i >= 0 ? i : (_cliente.Items.Count > 0 ? 0 : -1);
        _entrega.SelectedIndex = _borrador.Entrega == TipoEntrega.Estandar ? 0 : 1;
    }

    private async Task AgregarAsync()
    {
        if (_elemento.SelectedItem is not ItemCombo item) return;
        var linea = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<PedidoServicio>().CrearLineaAsync((string)item.Valor!, (int)_cantidad.Value));
        Preparar();
        if (_borrador.ClienteId is null && _cliente.SelectedItem is ItemCombo c) _borrador.SeleccionarCliente((Guid?)c.Valor);
        _borrador.DefinirEntrega((TipoEntrega)((ItemCombo)_entrega.SelectedItem!).Valor!);
        _borrador.AgregarLinea(linea);
        await ActualizarAsync();
    }

    private async Task CambiarCantidadAsync()
    {
        if (_grilla.CurrentRow?.Cells["Sku"].Value is not string sku) return;
        Preparar();
        _borrador.CambiarCantidad(sku, (int)_cantidad.Value);
        await ActualizarAsync();
    }

    private async Task QuitarAsync()
    {
        if (_grilla.CurrentRow?.Cells["Sku"].Value is not string sku) return;
        Preparar();
        _borrador.QuitarLinea(sku);
        await ActualizarAsync();
    }

    private async Task DeshacerAsync()
    {
        if (!_historial.Deshacer(_borrador)) FabricaControles.Informar("No hay cambios para deshacer.");
        SincronizarCombos();
        await ActualizarAsync();
    }

    private async Task RehacerAsync()
    {
        if (!_historial.Rehacer(_borrador)) FabricaControles.Informar("No hay cambios para rehacer.");
        SincronizarCombos();
        await ActualizarAsync();
    }

    private async Task GuardarAsync()
    {
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<PedidoServicio>().GuardarBorradorAsync(_borrador, _pedidoId));
        Mostrar(r);
        if (!r.Exito) return;
        _pedidoId = r.Valor;
        await NotificarAsync(EventoVista.PedidoCambio);
        await CargarAsync(EventoVista.PedidoCambio);
    }

    private async Task NuevoAsync()
    {
        if (_borrador.Lineas.Count > 0 && !FabricaControles.Confirmar("Se descartará el borrador actual (podrá recuperarlo con Deshacer). ¿Continuar?")) return;
        Preparar();   // el descarte queda en el historial: se puede deshacer
        _borrador.Vaciar();
        _pedidoId = null;
        await ActualizarAsync();
    }

    private Task PlantillaGuardarAsync()
    {
        _plantilla = _borrador.Clonar();   // Prototype: copia profunda
        FabricaControles.Informar("Plantilla guardada.");
        return Task.CompletedTask;
    }

    private async Task PlantillaAplicarAsync()
    {
        if (_plantilla is null) { FabricaControles.Informar("No hay plantilla guardada.", true); return; }
        Preparar();
        _borrador = _plantilla.Clonar();   // cada aplicación es un clon independiente de la plantilla
        _pedidoId = null;
        SincronizarCombos();
        await ActualizarAsync();
    }

    private async Task CargarGuardadoAsync()
    {
        if (_borradores.SelectedItem is not ItemCombo item) return;
        var id = (Guid)item.Valor!;
        var cargado = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<PedidoServicio>().CargarComoBorradorAsync(id));
        if (cargado is null) return;
        Preparar();
        _borrador = cargado;
        _pedidoId = id;
        SincronizarCombos();
        await ActualizarAsync();
    }
}
