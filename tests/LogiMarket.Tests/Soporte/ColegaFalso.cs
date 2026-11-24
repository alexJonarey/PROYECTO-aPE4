// ROL: doble de prueba de IColega: registra los eventos de refresco recibidos.
using LogiMarket.Application.Mediacion;

namespace LogiMarket.Tests.Soporte;

public sealed class Colega : IColega
{
    public Colega(string n, params EventoVista[] escucha) { Nombre = n; Escucha = escucha; }
    public string Nombre { get; }
    public IReadOnlyCollection<EventoVista> Escucha { get; }
    public List<EventoVista> Recibidos { get; } = new();
    public Task RefrescarAsync(EventoVista e) { Recibidos.Add(e); return Task.CompletedTask; }
}
