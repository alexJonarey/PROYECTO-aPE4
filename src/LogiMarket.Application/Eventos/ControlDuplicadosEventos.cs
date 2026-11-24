// ROL: idempotencia de observadores. Recuerda los Id de eventos ya manejados con éxito para no repetirlos
// cuando el Outbox reintenta un evento cuyo otro suscriptor falló.
using System.Collections.Concurrent;

namespace LogiMarket.Application.Eventos;

public sealed class ControlDuplicadosEventos
{
    private readonly ConcurrentDictionary<Guid, byte> _procesados = new();

    public bool YaProcesado(Guid id) => _procesados.ContainsKey(id);
    public void Marcar(Guid id) => _procesados[id] = 1;
}
