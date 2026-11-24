// PATRÓN: Observer — suscriptor #1: actualiza los contadores de MetricasSesion (Singleton) UNA vez por evento.
using LogiMarket.Application.Metricas;

namespace LogiMarket.Application.Eventos;

public sealed class ObservadorMetricas : IObservadorEvento
{
    private readonly MetricasSesion _metricas;
    private readonly ControlDuplicadosEventos _control = new();

    public ObservadorMetricas(MetricasSesion metricas) => _metricas = metricas;

    public string Nombre => "Metricas";

    public Task ManejarAsync(EventoNegocio evento)
    {
        if (_control.YaProcesado(evento.Id)) return Task.CompletedTask;
        switch (evento)
        {
            case PedidoPagadoEvento p: _metricas.RegistrarPedidoPagado(p.Total); break;
            case DespachoRegistradoEvento: _metricas.RegistrarDespacho(); break;
            case DevolucionAceptadaEvento d: _metricas.RegistrarDevolucion(d.Reembolso); break;
        }
        _control.Marcar(evento.Id);
        return Task.CompletedTask;
    }
}
