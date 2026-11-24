// ROL: pantalla 12b "Demostración y pruebas". Cambia el proveedor de pago simulado (Adapter/LSP), induce un
// fallo de cobro o de Outbox, procesa pendientes y mide el FLYWEIGHT con 1.000 filas. SOLO afecta a las
// pasarelas/notificadores SIMULADOS (requiere permiso Demostración); no altera reglas ni falsea resultados.
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class DemostracionVista : VistaBase
{
    private readonly ConfiguracionDemostracion _config;
    private readonly IRegistroNotificaciones _notificaciones;
    private readonly ComboBox _proveedor = FabricaControles.Combo(130), _medio = FabricaControles.Combo(90);
    private readonly CheckBox _falloCobro = new() { Text = "Forzar fallo de cobro", AutoSize = true, Margin = new Padding(6, 8, 6, 3) };
    private readonly CheckBox _falloOutbox = new() { Text = "Forzar fallo del notificador (Outbox)", AutoSize = true, Margin = new Padding(6, 8, 6, 3) };
    private readonly DataGridView _bandeja = FabricaControles.Grilla();
    private readonly TextBox _salida = new() { Multiline = true, ReadOnly = true, Height = 110, ScrollBars = ScrollBars.Vertical };
    private readonly List<Control> _acciones = new();
    private bool _cargando;

    public DemostracionVista(ContextoVista contexto, ConfiguracionDemostracion config, IRegistroNotificaciones notificaciones) : base(contexto)
    {
        _config = config; _notificaciones = notificaciones;
        _proveedor.Items.AddRange(new object[] { new ItemCombo("LEGADO (Adapter)", ProveedorPagoDemo.Legado), new ItemCombo("ALTERNATIVO", ProveedorPagoDemo.Alternativo) });
        _medio.Items.AddRange(new object[] { new ItemCombo("EMAIL", MedioNotificacion.Email), new ItemCombo("SMS", MedioNotificacion.Sms) });
        _proveedor.SelectedIndex = 0; _medio.SelectedIndex = 0;
        _proveedor.SelectionChangeCommitted += async (_, _) => await EjecutarSeguroAsync(AplicarAsync);
        _medio.SelectionChangeCommitted += async (_, _) => await EjecutarSeguroAsync(AplicarAsync);
        _falloCobro.CheckedChanged += async (_, _) => { if (!_cargando) await EjecutarSeguroAsync(AplicarAsync); };
        _falloOutbox.CheckedChanged += async (_, _) => { if (!_cargando) await EjecutarSeguroAsync(AplicarAsync); };
        _acciones.AddRange(new Control[] { _proveedor, _medio, _falloCobro, _falloOutbox });
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }

        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("Proveedor de pago"), _proveedor, FabricaControles.Etiqueta("Medio de aviso"), _medio, _falloCobro, _falloOutbox);
        var fila2 = FabricaControles.Fila(B("Procesar Outbox ahora", ProcesarOutboxAsync), B("Medir Flyweight (1.000 filas)", FlyweightAsync),
                                          FabricaControles.Boton("Ver bandeja de notificaciones", async (_, _) => await EjecutarSeguroAsync(() => CargarAsync(EventoVista.ConfiguracionCambio))));
        Controls.Add(FabricaControles.Apilar((fila1, false), (fila2, false), (FabricaControles.Etiqueta("Bandeja de notificaciones simuladas"), false), (_bandeja, true), (_salida, false)));
    }

    public override string Nombre => "Demostracion";
    public override IReadOnlyCollection<EventoVista> Escucha => new[] { EventoVista.SesionCambio, EventoVista.PedidoConfirmado, EventoVista.DespachoCambio, EventoVista.DevolucionProcesada };

    protected override Task CargarAsync(EventoVista evento)
    {
        _cargando = true;
        _proveedor.SelectedIndex = _config.Proveedor == ProveedorPagoDemo.Legado ? 0 : 1;
        _medio.SelectedIndex = _config.Medio == MedioNotificacion.Email ? 0 : 1;
        _falloCobro.Checked = _config.ForzarFalloCobro;
        _falloOutbox.Checked = _config.ForzarFalloOutbox;
        _cargando = false;
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.Demostracion);
        FabricaControles.Enlazar(_bandeja, _notificaciones.Obtener().Select(n => new { Fecha = n.Fecha.ToLocalTime(), Medio = n.Medio.ToString().ToUpperInvariant(), n.Destinatario, n.Asunto, n.Mensaje }));
        return Task.CompletedTask;
    }

    private async Task AplicarAsync()
    {
        await Contexto.Autorizador.ExigirAsync(Permiso.Demostracion);
        _config.Proveedor = (ProveedorPagoDemo)((ItemCombo)_proveedor.SelectedItem!).Valor!;
        _config.Medio = (MedioNotificacion)((ItemCombo)_medio.SelectedItem!).Valor!;
        _config.ForzarFalloCobro = _falloCobro.Checked;
        _config.ForzarFalloOutbox = _falloOutbox.Checked;
        await NotificarAsync(EventoVista.ConfiguracionCambio);
    }

    private async Task ProcesarOutboxAsync()
    {
        await Contexto.Autorizador.ExigirAsync(Permiso.Demostracion);
        var n = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ProcesadorOutbox>().ProcesarPendientesAsync());
        FabricaControles.Informar($"Eventos Outbox procesados con éxito: {n}.");
        await NotificarAsync(EventoVista.PedidoConfirmado);
        await CargarAsync(EventoVista.ConfiguracionCambio);
    }

    // Mide con GC forzado el mismo conjunto de 1.000 filas con y sin Flyweight (condiciones equivalentes).
    private Task FlyweightAsync()
    {
        const int filas = 1000;
        string[] skus = { "P01", "P02", "P03", "P04", "P05" };

        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
        var antesCon = GC.GetTotalMemory(true);
        var fabrica = new CatalogoVisualFlyweightFactory();
        var conFlyweight = Enumerable.Range(0, filas).Select(i =>
            new FilaCatalogoVista(fabrica.Obtener(skus[i % 5], $"Producto {skus[i % 5]}", "Categoria", "Descripcion larga compartida del producto " + skus[i % 5]), i, 1, 10m)).ToList();
        var memCon = GC.GetTotalMemory(true) - antesCon;
        var compartido = ReferenceEquals(conFlyweight[0].Metadatos, conFlyweight[5].Metadatos);

        GC.KeepAlive(conFlyweight);
        conFlyweight = null;
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
        var antesSin = GC.GetTotalMemory(true);
        var sinFlyweight = Enumerable.Range(0, filas).Select(i =>
            new FilaCatalogoVista(new MetadatosSku(skus[i % 5], $"Producto {skus[i % 5]}", "Categoria", "Descripcion larga compartida del producto " + skus[i % 5]), i, 1, 10m)).ToList();
        var memSin = GC.GetTotalMemory(true) - antesSin;
        GC.KeepAlive(sinFlyweight);

        _salida.Text = $"Filas de vista: {filas}\r\nInstancias de metadatos con Flyweight: {fabrica.InstanciasCompartidas}  |  sin Flyweight: {filas}\r\n" +
                       $"ReferenceEquals(fila0, fila5) = {compartido}\r\n" +
                       $"Memoria aprox. con Flyweight: {memCon:N0} B  |  sin Flyweight: {memSin:N0} B  (GC forzado, mismas 1.000 filas)";
        return Task.CompletedTask;
    }
}
