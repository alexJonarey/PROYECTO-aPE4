// ROL: pantalla 09 "Devoluciones". Devolución TOTAL de pedidos ENTREGADOS mediante ProcesarDevolucionCommand;
// el plazo y la inspección por motivo los resuelve el Template Method del dominio. Pide confirmación porque
// la acción es irreversible.
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Enums;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class DevolucionesVista : VistaBase
{
    private readonly InvocadorComandos _invocador;
    private readonly ComboBox _pedidos = FabricaControles.Combo(460), _motivo = FabricaControles.Combo(160);
    private readonly CheckBox _sinUso = new() { Text = "Producto sin uso", AutoSize = true, Margin = new Padding(6, 8, 6, 3) };
    private readonly Label _info = new()
    {
        AutoSize = true, Margin = new Padding(6), ForeColor = Color.DimGray,
        Text = "DEFECTO: hasta 30 días tras la entrega. ARREPENTIMIENTO: hasta 7 días y producto sin uso.\nReembolso = productos con descuento; NO incluye la tarifa de envío."
    };
    private readonly List<Control> _acciones = new();

    public DevolucionesVista(ContextoVista contexto, InvocadorComandos invocador) : base(contexto)
    {
        _invocador = invocador;
        _motivo.Items.AddRange(new object[] { new ItemCombo("DEFECTO", MotivoDevolucion.Defecto), new ItemCombo("ARREPENTIMIENTO", MotivoDevolucion.Arrepentimiento) });
        _motivo.SelectedIndex = 0;
        var procesar = FabricaControles.Boton("Procesar devolución total", async (_, _) => await EjecutarSeguroAsync(ProcesarAsync));
        _acciones.Add(procesar);
        var fila = FabricaControles.Fila(FabricaControles.Etiqueta("Pedido entregado"), _pedidos, FabricaControles.Etiqueta("Motivo"), _motivo, _sinUso, procesar);
        Controls.Add(FabricaControles.Apilar((fila, false), (_info, false)));
    }

    public override string Nombre => "Devoluciones";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.DespachoCambio, EventoVista.DevolucionProcesada, EventoVista.PedidoCambio
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var lista = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync("ESTADO = ENTREGADO"));
        var previo = (_pedidos.SelectedItem as ItemCombo)?.Valor;
        _pedidos.Items.Clear();
        foreach (var p in lista.Where(x => !x.Devuelto)) _pedidos.Items.Add(new ItemCombo($"{p.Numero} - {p.Cliente} - USD {p.Total:0.00}", p.Id));
        var idx = _pedidos.Items.Cast<ItemCombo>().ToList().FindIndex(i => Equals(i.Valor, previo));
        _pedidos.SelectedIndex = idx >= 0 ? idx : (_pedidos.Items.Count > 0 ? 0 : -1);
        foreach (var c in _acciones) c.Enabled = Puede(Permiso.DevolverPedido);
    }

    private async Task ProcesarAsync()
    {
        if (_pedidos.SelectedItem is not ItemCombo i) return;
        if (!FabricaControles.Confirmar("La devolución reintegra el stock y genera el reembolso simulado. Es irreversible. ¿Continuar?")) return;
        var id = (Guid)i.Valor!;
        var motivo = (MotivoDevolucion)((ItemCombo)_motivo.SelectedItem!).Valor!;
        var sinUso = _sinUso.Checked;
        var r = await Ejecutor.EjecutarAsync(sp => _invocador.EjecutarAsync(new ProcesarDevolucionCommand(sp.GetRequiredService<ProcesarDevolucionServicio>(), id, motivo, sinUso)));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.DevolucionProcesada);
        await CargarAsync(EventoVista.DevolucionProcesada);
    }
}
