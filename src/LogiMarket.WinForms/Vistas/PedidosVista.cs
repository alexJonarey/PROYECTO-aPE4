// ROL: pantalla 06 "Pedidos e historial". Filtro con el INTÉRPRETE (ESTADO = PAGADO AND TOTAL >= 50),
// validación (Chain) y cancelación mediante el patrón COMMAND (el invocador registra comando y resultado).
using System.Text;
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Pedidos;
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class PedidosVista : VistaBase
{
    private readonly InvocadorComandos _invocador;
    private readonly DataGridView _grilla = FabricaControles.Grilla();
    private readonly TextBox _filtro = FabricaControles.Caja(320, "Filtro");
    private readonly TextBox _detalle = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Height = 150, Font = new Font("Consolas", 9f) };
    private readonly List<Control> _acciones = new();

    public PedidosVista(ContextoVista contexto, InvocadorComandos invocador) : base(contexto)
    {
        _invocador = invocador;
        _grilla.SelectionChanged += async (_, _) => await EjecutarSeguroAsync(MostrarDetalleAsync);
        Button B(string t, Func<Task> a, bool restringido) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); if (restringido) _acciones.Add(b); return b; }
        var fila = FabricaControles.Fila(FabricaControles.Etiqueta("Filtro (ej: ESTADO = PAGADO AND TOTAL >= 50):"), _filtro,
            B("Aplicar", () => CargarAsync(EventoVista.PedidoCambio), false), B("Limpiar", async () => { _filtro.Clear(); await CargarAsync(EventoVista.PedidoCambio); }, false),
            B("Validar pedido", ValidarAsync, true), B("Cancelar pedido", CancelarAsync, true));
        Controls.Add(FabricaControles.Apilar((fila, false), (_grilla, true), (_detalle, false)));
    }

    public override string Nombre => "Pedidos";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.PedidoCambio, EventoVista.PedidoConfirmado, EventoVista.DespachoCambio, EventoVista.DevolucionProcesada
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var filtro = _filtro.Text;
        var lista = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync(filtro));
        FabricaControles.Enlazar(_grilla, lista);
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.ValidarPedido) || Puede(Permiso.CancelarPedido);
    }

    private PedidoResumenDto? Seleccionado => _grilla.CurrentRow?.DataBoundItem as PedidoResumenDto;

    private async Task MostrarDetalleAsync()
    {
        if (Seleccionado is not { } sel) { _detalle.Text = ""; return; }
        var p = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ObtenerAsync(sel.Id));
        if (p is null) return;
        var sb = new StringBuilder();
        sb.AppendLine($"{p.Numero} | {p.Cliente?.Nombre} | {p.Estado} | {p.Entrega}{(p.EstaDevuelto ? " | DEVUELTO" : "")}");
        foreach (var l in p.Lineas)
            sb.AppendLine($"  {l.Sku} x{l.Cantidad} = {l.Subtotal:0.00}" + (l.EsKit ? "  [" + string.Join(", ", l.Componentes.Select(c => $"{c.Sku}x{c.CantidadPorUnidad}")) + "]" : ""));
        sb.AppendLine($"Subtotal {p.Subtotal:0.00} - Descuento {p.Descuento:0.00} ({p.PoliticaDescuento}) + Tarifa {p.Tarifa:0.00} = TOTAL {p.Total:0.00}");
        sb.AppendLine("Historial:");
        foreach (var h in p.Historial.OrderBy(x => x.Fecha))
            sb.AppendLine($"  {h.Fecha.ToLocalTime():yyyy-MM-dd HH:mm:ss}  {h.EstadoAnterior?.ToString() ?? "-"} -> {h.EstadoNuevo}  ({h.Usuario})");
        _detalle.Text = sb.ToString();
    }

    private async Task ValidarAsync()
    {
        if (Seleccionado is not { } sel) { FabricaControles.Informar("Seleccione un pedido.", true); return; }
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<PedidoServicio>().ValidarAsync(sel.Id));
        Mostrar(r);
        await NotificarAsync(EventoVista.PedidoCambio);
        await CargarAsync(EventoVista.PedidoCambio);
    }

    private async Task CancelarAsync()
    {
        if (Seleccionado is not { } sel) { FabricaControles.Informar("Seleccione un pedido.", true); return; }
        if (!FabricaControles.Confirmar($"¿Cancelar el pedido {sel.Numero}? Esta acción es irreversible.")) return;
        var r = await Ejecutor.EjecutarAsync(sp => _invocador.EjecutarAsync(new CancelarPedidoCommand(sp.GetRequiredService<CancelarPedidoServicio>(), sel.Id)));
        Mostrar(r);
        await NotificarAsync(EventoVista.PedidoCambio);
        await CargarAsync(EventoVista.PedidoCambio);
    }
}
