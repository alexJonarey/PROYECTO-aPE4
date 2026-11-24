// ROL: pantalla 08 "Despacho y entrega". BODEGA/ADMIN despachan (DespacharPedidoCommand) y entregan.
// La guía y etiqueta salen de la familia ESTÁNDAR/EXPRÉS (Abstract Factory) en Application. Incluye
// consulta de seguimiento por guía.
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class DespachoVista : VistaBase
{
    private readonly InvocadorComandos _invocador;
    private readonly ComboBox _pedidos = FabricaControles.Combo(460);
    private readonly TextBox _guia = FabricaControles.Caja(200, "Guía");
    private readonly TextBox _seguimiento = new() { Multiline = true, ReadOnly = true, Height = 90, ScrollBars = ScrollBars.Vertical };
    private readonly List<Control> _acciones = new();

    public DespachoVista(ContextoVista contexto, InvocadorComandos invocador) : base(contexto)
    {
        _invocador = invocador;
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }
        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("Pedido"), _pedidos, B("Despachar", DespacharAsync), B("Marcar entregado", EntregarAsync));
        var consultar = FabricaControles.Boton("Consultar seguimiento", async (_, _) => await EjecutarSeguroAsync(SeguimientoAsync));
        var fila2 = FabricaControles.Fila(FabricaControles.Etiqueta("Guía"), _guia, consultar);
        Controls.Add(FabricaControles.Apilar((fila1, false), (fila2, false), (_seguimiento, false)));
    }

    public override string Nombre => "Despacho";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.PedidoConfirmado, EventoVista.DespachoCambio, EventoVista.PedidoCambio
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var lista = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync("ESTADO = PAGADO OR ESTADO = DESPACHADO"));
        var previo = (_pedidos.SelectedItem as ItemCombo)?.Valor;
        _pedidos.Items.Clear();
        foreach (var p in lista) _pedidos.Items.Add(new ItemCombo($"{p.Numero} - {p.Cliente} - {p.Estado} - {p.Entrega}", p.Id));
        var idx = _pedidos.Items.Cast<ItemCombo>().ToList().FindIndex(i => Equals(i.Valor, previo));
        _pedidos.SelectedIndex = idx >= 0 ? idx : (_pedidos.Items.Count > 0 ? 0 : -1);
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.DespacharPedido) || Puede(Permiso.EntregarPedido);
    }

    private async Task DespacharAsync()
    {
        if (_pedidos.SelectedItem is not ItemCombo i) return;
        var id = (Guid)i.Valor!;
        var r = await Ejecutor.EjecutarAsync(sp => _invocador.EjecutarAsync(new DespacharPedidoCommand(sp.GetRequiredService<DespacharPedidoServicio>(), id)));
        Mostrar(r);
        await NotificarAsync(EventoVista.DespachoCambio);
        await CargarAsync(EventoVista.DespachoCambio);
    }

    private async Task EntregarAsync()
    {
        if (_pedidos.SelectedItem is not ItemCombo i) return;
        if (!FabricaControles.Confirmar("¿Confirmar la entrega del pedido? No se puede retroceder el estado.")) return;
        var id = (Guid)i.Valor!;
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<EntregarPedidoServicio>().EntregarAsync(id));
        Mostrar(r);
        await NotificarAsync(EventoVista.DespachoCambio);
        await CargarAsync(EventoVista.DespachoCambio);
    }

    private async Task SeguimientoAsync()
    {
        var s = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().SeguimientoPorGuiaAsync(_guia.Text));
        _seguimiento.Text = s is null
            ? "Guía no encontrada."
            : $"{s.Guia}  |  Pedido {s.Numero}  |  {s.Estado}\r\n{s.Etiqueta}\r\nEntrega estimada: {s.Estimada:yyyy-MM-dd}   Entregado: {(s.Entrega?.ToString("yyyy-MM-dd HH:mm") ?? "pendiente")}";
    }
}
