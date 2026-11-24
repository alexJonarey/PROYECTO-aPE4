// ROL: pantalla 10 "Inventario y movimientos": existencias con alerta de stock bajo y kardex
// (movimientos positivos y negativos con motivo y referencia). Se refresca por el Mediator.
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class InventarioVista : VistaBase
{
    private readonly DataGridView _existencias = FabricaControles.Grilla(), _movimientos = FabricaControles.Grilla();
    private readonly TextBox _sku = FabricaControles.Caja(80, "SKU");

    public InventarioVista(ContextoVista contexto) : base(contexto)
    {
        var filtrar = FabricaControles.Boton("Filtrar movimientos", async (_, _) => await EjecutarSeguroAsync(() => CargarAsync(EventoVista.CatalogoCambio)));
        var fila = FabricaControles.Fila(FabricaControles.Etiqueta("SKU (movimientos):"), _sku, filtrar);
        Controls.Add(FabricaControles.Apilar((FabricaControles.Etiqueta("Existencias"), false), (_existencias, true), (fila, false), (_movimientos, true)));
    }

    public override string Nombre => "Inventario";
    public override IReadOnlyCollection<EventoVista> Escucha => new[]
    {
        EventoVista.SesionCambio, EventoVista.CatalogoCambio, EventoVista.PedidoConfirmado, EventoVista.DevolucionProcesada
    };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var sku = string.IsNullOrWhiteSpace(_sku.Text) ? null : _sku.Text.Trim().ToUpperInvariant();
        var (existencias, movimientos) = await Ejecutor.EjecutarAsync(async sp =>
        {
            var s = sp.GetRequiredService<ConsultasInventarioServicio>();
            return (await s.ExistenciasAsync(), await s.MovimientosAsync(sku));
        });
        FabricaControles.Enlazar(_existencias, existencias.Select(p => new { p.Sku, p.Nombre, p.Stock, Alerta = p.Stock <= 3 ? "STOCK BAJO" : "" }));
        FabricaControles.Enlazar(_movimientos, movimientos.Select(m => new { Fecha = m.Fecha.ToLocalTime(), m.Sku, m.Cantidad, m.Motivo, m.Referencia, m.Usuario }));
    }
}
