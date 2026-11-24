// ROL: pantalla 12a "Auditoría y métricas": bitácora (negocio, pago, seguridad, eventos), historial del
// invocador de comandos (Command) y contadores del Singleton MetricasSesion.
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Metricas;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class AuditoriaVista : VistaBase
{
    private readonly InvocadorComandos _invocador;
    private readonly MetricasSesion _metricas;
    private readonly DataGridView _auditoria = FabricaControles.Grilla(), _comandos = FabricaControles.Grilla();
    private readonly ComboBox _tipo = FabricaControles.Combo(130);
    private readonly Label _resumen = new() { AutoSize = true, Margin = new Padding(6) };

    public AuditoriaVista(ContextoVista contexto, InvocadorComandos invocador, MetricasSesion metricas) : base(contexto)
    {
        _invocador = invocador; _metricas = metricas;
        _tipo.Items.AddRange(new object[] { "(todos)", "NEGOCIO", "SEGURIDAD", "PAGO", "EVENTO", "COMANDO" });
        _tipo.SelectedIndex = 0;
        var filtrar = FabricaControles.Boton("Filtrar", async (_, _) => await EjecutarSeguroAsync(() => CargarAsync(EventoVista.PedidoCambio)));
        var fila = FabricaControles.Fila(FabricaControles.Etiqueta("Tipo"), _tipo, filtrar);
        Controls.Add(FabricaControles.Apilar((_resumen, false), (fila, false), (_auditoria, true),
            (FabricaControles.Etiqueta("Historial del invocador de comandos"), false), (_comandos, true)));
    }

    public override string Nombre => "Auditoria";
    public override IReadOnlyCollection<EventoVista> Escucha => Enum.GetValues<EventoVista>();

    protected override async Task CargarAsync(EventoVista evento)
    {
        var tipo = _tipo.SelectedIndex <= 0 ? null : (string)_tipo.SelectedItem!;
        var (lista, pendientes) = await Ejecutor.EjecutarAsync(async sp =>
        {
            var s = sp.GetRequiredService<ConsultasAuditoriaServicio>();
            return (await s.ListarAsync(tipo), await s.EventosPendientesAsync());
        });
        FabricaControles.Enlazar(_auditoria, lista.Select(a => new { Fecha = a.Fecha.ToLocalTime(), a.Usuario, a.Tipo, a.Accion, a.Detalle, a.Correlacion }));
        FabricaControles.Enlazar(_comandos, _invocador.Historial.Select(c => new { Fecha = c.Fecha.ToLocalTime(), c.Comando, c.Entrada, c.Exito, c.Resultado }));
        _resumen.Text = $"Pagados {_metricas.PedidosPagados} | Despachos {_metricas.Despachos} | Devoluciones {_metricas.Devoluciones} | Rechazos {_metricas.ConfirmacionesRechazadas} | " +
                        $"Notificaciones {_metricas.Notificaciones} | Outbox pendiente {pendientes}";
    }
}
