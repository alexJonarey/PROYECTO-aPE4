// ROL: pantalla 07 "Confirmación y cobro". Ejecuta ConfirmarPedidoCommand por el invocador (Command) que
// llama a la FACADE. Muestra el resumen de importes y permite reintentar con la MISMA clave de idempotencia
// para demostrar que no existe cobro doble. Al terminar notifica al Mediator (stock/pedidos/métricas).
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class CobroVista : VistaBase
{
    private readonly InvocadorComandos _invocador;
    private readonly ConfiguracionDemostracion _config;
    private readonly ComboBox _pedidos = FabricaControles.Combo(420);
    private readonly Label _resumen = new() { AutoSize = true, Font = new Font("Segoe UI", 11f), Margin = new Padding(6) };
    private readonly Label _proveedor = new() { AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(6) };
    private readonly List<Control> _acciones = new();
    private string? _ultimaClave;
    private Guid? _ultimoPedido;

    public CobroVista(ContextoVista contexto, InvocadorComandos invocador, ConfiguracionDemostracion config) : base(contexto)
    {
        _invocador = invocador; _config = config;
        _pedidos.SelectedIndexChanged += (_, _) => Resumir();
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }
        var fila = FabricaControles.Fila(FabricaControles.Etiqueta("Pedido por cobrar"), _pedidos,
            B("Confirmar y cobrar", () => ConfirmarAsync(false)), B("Reintentar con la misma clave", () => ConfirmarAsync(true)));
        Controls.Add(FabricaControles.Apilar((fila, false), (_resumen, false), (_proveedor, false)));
    }

    public override string Nombre => "Cobro";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.PedidoCambio, EventoVista.PedidoConfirmado, EventoVista.ConfiguracionCambio
    };

    private readonly List<PedidoResumenDto> _datos = new();

    protected override async Task CargarAsync(EventoVista evento)
    {
        var lista = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync("ESTADO = BORRADOR OR ESTADO = VALIDADO"));
        _datos.Clear(); _datos.AddRange(lista);
        var previo = (_pedidos.SelectedItem as ItemCombo)?.Valor;
        _pedidos.Items.Clear();
        foreach (var p in lista) _pedidos.Items.Add(new ItemCombo($"{p.Numero} - {p.Cliente} - {p.Estado} - USD {p.Total:0.00}", p.Id));
        var idx = _pedidos.Items.Cast<ItemCombo>().ToList().FindIndex(i => Equals(i.Valor, previo));
        _pedidos.SelectedIndex = idx >= 0 ? idx : (_pedidos.Items.Count > 0 ? 0 : -1);
        _proveedor.Text = $"Proveedor de pago simulado activo: {_config.Proveedor}   |   Fallo de cobro forzado: {(_config.ForzarFalloCobro ? "SÍ" : "no")}";
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.CobrarPedido);
        Resumir();
    }

    private void Resumir()
    {
        if (_pedidos.SelectedItem is not ItemCombo i) { _resumen.Text = "No hay pedidos pendientes de cobro."; return; }
        var p = _datos.First(x => x.Id.Equals(i.Valor));
        _resumen.Text = $"Subtotal {p.Subtotal:0.00}  -  Descuento {p.Descuento:0.00}  +  Entrega {p.Tarifa:0.00}  =  TOTAL USD {p.Total:0.00}";
    }

    private async Task ConfirmarAsync(bool reintento)
    {
        Guid id; string clave;
        if (reintento)
        {
            if (_ultimaClave is null || _ultimoPedido is null) { FabricaControles.Informar("Aún no hay una confirmación previa que reintentar.", true); return; }
            id = _ultimoPedido.Value; clave = _ultimaClave;
        }
        else
        {
            if (_pedidos.SelectedItem is not ItemCombo i) return;
            id = (Guid)i.Valor!;
            if (!FabricaControles.Confirmar("Se realizará el cobro simulado y se descontará el stock. ¿Confirmar?")) return;
            clave = Guid.NewGuid().ToString("N");
            _ultimaClave = clave; _ultimoPedido = id;
        }
        var r = await Ejecutor.EjecutarAsync(sp => _invocador.EjecutarAsync(new ConfirmarPedidoCommand(sp.GetRequiredService<ConfirmacionPedidoFacade>(), id, clave)));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.PedidoConfirmado);
        await CargarAsync(EventoVista.PedidoConfirmado);
    }
}
