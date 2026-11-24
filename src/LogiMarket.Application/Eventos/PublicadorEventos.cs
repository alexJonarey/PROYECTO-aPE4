// PATRÓN: Observer — SUJETO concreto.
// POR QUÉ: mantiene la lista de suscriptores y los invoca. Si alguno falla, lanza AggregateException
// DESPUÉS de intentar con todos; el Outbox dejará el evento pendiente para reintentar (los observadores
// ignoran duplicados por Id, así no se procesa dos veces).
namespace LogiMarket.Application.Eventos;

public sealed class PublicadorEventos : IPublicadorEventos
{
    private readonly List<IObservadorEvento> _observadores = new();
    private readonly object _candado = new();

    public PublicadorEventos(IEnumerable<IObservadorEvento> observadores)
    {
        foreach (var o in observadores) Suscribir(o);
    }

    public void Suscribir(IObservadorEvento observador)
    {
        lock (_candado) { if (!_observadores.Contains(observador)) _observadores.Add(observador); }
    }

    public async Task PublicarAsync(EventoNegocio evento)
    {
        List<IObservadorEvento> copia;
        lock (_candado) copia = _observadores.ToList();
        var errores = new List<Exception>();
        foreach (var o in copia)
        {
            try { await o.ManejarAsync(evento); }
            catch (Exception ex) { errores.Add(new InvalidOperationException($"{o.Nombre}: {ex.Message}", ex)); }
        }
        if (errores.Count > 0) throw new AggregateException("Falló al menos un observador.", errores);
    }
}
