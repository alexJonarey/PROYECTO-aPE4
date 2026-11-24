// ROL: pantalla 02 "Panel general": resumen operativo (métricas del Singleton, eventos Outbox pendientes
// y alertas de stock bajo). Solo lectura; se refresca por el Mediator ante cualquier operación.
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Metricas;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class PanelGeneralVista : VistaBase
{
    private readonly MetricasSesion _metricas;
    private readonly Label _resumen = new() { AutoSize = true, Font = new Font("Segoe UI", 11f), Margin = new Padding(6) };
    private readonly DataGridView _alertas = FabricaControles.Grilla();

    public PanelGeneralVista(ContextoVista contexto, MetricasSesion metricas) : base(contexto)
    {
        _metricas = metricas;
        Controls.Add(FabricaControles.Apilar(
            (_resumen, false),
            (FabricaControles.Etiqueta("Alertas de stock bajo (<= 3 unidades):"), false),
            (_alertas, true)));
    }

    public override string Nombre => "Panel";
    public override IReadOnlyCollection<EventoVista> Escucha => Enum.GetValues<EventoVista>();

    protected override async Task CargarAsync(EventoVista evento)
    {
        var (existencias, pendientes) = await Ejecutor.EjecutarAsync(async sp =>
            (await sp.GetRequiredService<ConsultasInventarioServicio>().ExistenciasAsync(),
             await sp.GetRequiredService<ConsultasAuditoriaServicio>().EventosPendientesAsync()));
        _resumen.Text =
            $"Pedidos pagados: {_metricas.PedidosPagados}    Despachos: {_metricas.Despachos}    Devoluciones: {_metricas.Devoluciones}\n" +
            $"Confirmaciones rechazadas: {_metricas.ConfirmacionesRechazadas}    Notificaciones: {_metricas.Notificaciones}\n" +
            $"Total vendido (sesión): USD {_metricas.TotalVendido:0.00}    Reembolsado: USD {_metricas.TotalReembolsado:0.00}\n" +
            $"Eventos Outbox pendientes: {pendientes}";
        FabricaControles.Enlazar(_alertas, existencias.Where(p => p.Stock <= 3).Select(p => new { p.Sku, p.Nombre, p.Stock }));
    }
}
