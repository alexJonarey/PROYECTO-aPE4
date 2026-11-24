// ROL: ventana principal con navegación por pestañas. Registra cada vista en el Mediator y le avisa que
// la sesión cambió. Los permisos se aplican en Application; aquí solo se informa el usuario/rol.
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Metricas;
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using LogiMarket.WinForms.Vistas;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms;

public sealed class MainForm : Form, IColega
{
    private readonly EjecutorOperaciones _ejecutor;
    private readonly IMediador _mediador;
    private readonly ISesionUsuario _sesion;
    private readonly MetricasSesion _metricas;
    private readonly Label _estado = new() { AutoSize = true, Margin = new Padding(8, 8, 8, 4) };
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly List<IColega> _registrados = new();

    public MainForm(IServiceProvider sp, EjecutorOperaciones ejecutor, IMediador mediador, ISesionUsuario sesion, MetricasSesion metricas)
    {
        _ejecutor = ejecutor; _mediador = mediador; _sesion = sesion; _metricas = metricas;
        Text = "LogiMarket 360";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1180, 760);
        MinimumSize = new Size(900, 600);

        var cerrar = FabricaControles.Boton("Cerrar sesión", async (_, _) => await CerrarSesionAsync());
        var barra = FabricaControles.Fila(_estado, cerrar);
        barra.Dock = DockStyle.Top;

        Agregar("Panel general", sp.GetRequiredService<PanelGeneralVista>());
        Agregar("Catálogo y kits", sp.GetRequiredService<CatalogoVista>());
        Agregar("Clientes", sp.GetRequiredService<ClientesVista>());
        Agregar("Carrito / borrador", sp.GetRequiredService<CarritoVista>());
        Agregar("Pedidos e historial", sp.GetRequiredService<PedidosVista>());
        Agregar("Cobro", sp.GetRequiredService<CobroVista>());
        Agregar("Despacho", sp.GetRequiredService<DespachoVista>());
        Agregar("Devoluciones", sp.GetRequiredService<DevolucionesVista>());
        Agregar("Inventario", sp.GetRequiredService<InventarioVista>());
        Agregar("Reportes / comprobantes", sp.GetRequiredService<ReportesVista>());
        Agregar("Auditoría y métricas", sp.GetRequiredService<AuditoriaVista>());
        Agregar("Demostración", sp.GetRequiredService<DemostracionVista>());

        Controls.Add(_tabs);
        Controls.Add(barra);
        _mediador.Registrar(this);
        _registrados.Add(this);
        FormClosed += (_, _) => { foreach (var c in _registrados) _mediador.Anular(c); };   // evita colegas huérfanos tras cerrar sesión
        Shown += async (_, _) => await _mediador.NotificarAsync(null, EventoVista.SesionCambio);
    }

    public bool CerroSesion { get; private set; }

    public string Nombre => "Principal";
    public IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.PedidoConfirmado, EventoVista.DespachoCambio, EventoVista.DevolucionProcesada
    };

    public Task RefrescarAsync(EventoVista evento)
    {
        var u = _sesion.Actual;
        _estado.Text = $"Usuario: {u?.Nombre} ({u?.Rol})   |   Pagados: {_metricas.PedidosPagados}   Despachos: {_metricas.Despachos}   " +
                       $"Devoluciones: {_metricas.Devoluciones}   Vendido: USD {_metricas.TotalVendido:0.00}";
        return Task.CompletedTask;
    }

    private void Agregar(string titulo, VistaBase vista)
    {
        var pagina = new TabPage(titulo) { UseVisualStyleBackColor = true };
        pagina.Controls.Add(vista);
        _tabs.TabPages.Add(pagina);
        _mediador.Registrar(vista);
        _registrados.Add(vista);
    }

    private async Task CerrarSesionAsync()
    {
        await _ejecutor.EjecutarSinResultadoAsync(sp => sp.GetRequiredService<AutenticacionServicio>().CerrarSesionAsync());
        CerroSesion = true;
        Close();
    }
}
