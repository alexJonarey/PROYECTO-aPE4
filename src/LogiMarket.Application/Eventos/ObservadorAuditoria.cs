// PATRÓN: Observer — suscriptor #2: deja constancia de cada evento de negocio en la bitácora.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Eventos;

public sealed class ObservadorAuditoria : IObservadorEvento
{
    private readonly IRegistradorAuditoria _auditoria;
    private readonly ControlDuplicadosEventos _control = new();

    public ObservadorAuditoria(IRegistradorAuditoria auditoria) => _auditoria = auditoria;

    public string Nombre => "Auditoria";

    public async Task ManejarAsync(EventoNegocio evento)
    {
        if (_control.YaProcesado(evento.Id)) return;
        await _auditoria.RegistrarAsync("EVENTO", evento.Tipo, $"Evento {evento.Id:N}", evento.Id.ToString("N")[..8]);
        _control.Marcar(evento.Id);
    }
}
