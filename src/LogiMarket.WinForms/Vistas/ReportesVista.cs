// ROL: pantalla 11 "Reportes y comprobantes". Consulta con el Interpreter, comprobantes de venta/devolución
// emitidos por el BRIDGE (2 comprobantes x 2 salidas: VistaPrevia y ArchivoTXT) y reportes de kits con
// el VISITOR (desglose físico y peso logístico). La vista previa se alimenta del búfer del puerto.
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Reportes;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class ReportesVista : VistaBase
{
    private readonly DataGridView _grilla = FabricaControles.Grilla();
    private readonly TextBox _filtro = FabricaControles.Caja(300, "Filtro"), _kit = FabricaControles.Caja(130, "SKU de kit");
    private readonly ComboBox _salida = FabricaControles.Combo(120);
    private readonly TextBox _vista = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Height = 190, Font = new Font("Consolas", 9f), WordWrap = false };

    public ReportesVista(ContextoVista contexto, IBufferVistaPrevia buffer) : base(contexto)
    {
        buffer.Publicado += (titulo, contenido) =>
        {
            void Mostrar() => _vista.Text = $"== {titulo} ==\r\n{contenido.Replace("\n", "\r\n")}";
            if (InvokeRequired) BeginInvoke(Mostrar); else Mostrar();
        };
        _salida.Items.AddRange(new object[] { "VistaPrevia", "ArchivoTXT" });
        _salida.SelectedIndex = 0;
        Button B(string t, Func<Task> a) => FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a));
        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("Filtro:"), _filtro, B("Consultar", () => CargarAsync(EventoVista.PedidoCambio)));
        var fila2 = FabricaControles.Fila(FabricaControles.Etiqueta("Salida"), _salida,
            B("Comprobante de venta", () => EmitirAsync(true)), B("Comprobante de devolución", () => EmitirAsync(false)));
        var fila3 = FabricaControles.Fila(FabricaControles.Etiqueta("Reporte de kit (SKU)"), _kit, B("Desglose y peso (Visitor)", ReporteKitAsync));
        Controls.Add(FabricaControles.Apilar((fila1, false), (_grilla, true), (fila2, false), (fila3, false), (_vista, false)));
    }

    public override string Nombre => "Reportes";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.PedidoCambio, EventoVista.PedidoConfirmado, EventoVista.DespachoCambio, EventoVista.DevolucionProcesada
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var filtro = _filtro.Text;
        var lista = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ConsultasPedidoServicio>().ListarAsync(filtro));
        FabricaControles.Enlazar(_grilla, lista);
    }

    private async Task EmitirAsync(bool venta)
    {
        if (_grilla.CurrentRow?.DataBoundItem is not PedidoResumenDto p) { FabricaControles.Informar("Seleccione un pedido.", true); return; }
        var salida = (string)_salida.SelectedItem!;
        var r = await Ejecutor.EjecutarAsync(sp => venta
            ? sp.GetRequiredService<ReportesServicio>().EmitirComprobanteVentaAsync(p.Id, salida)
            : sp.GetRequiredService<ReportesServicio>().EmitirComprobanteDevolucionAsync(p.Id, salida));
        if (r.Exito && salida == "ArchivoTXT") FabricaControles.Informar($"Archivo generado:\n{r.Valor}");
        else if (!r.Exito) Mostrar(r);
    }

    private async Task ReporteKitAsync()
    {
        var (desglose, peso) = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ReportesServicio>().ReporteKitAsync(_kit.Text));
        _vista.Text = $"Desglose físico de {_kit.Text.ToUpperInvariant()}:\r\n" +
                      string.Join("\r\n", desglose.Select(d => $"  {d.Key} x{d.Value}")) + $"\r\nPeso logístico total: {peso:0.00} kg";
    }
}
