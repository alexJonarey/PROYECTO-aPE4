// PATRÓN: Mediator (comportamental) — COLEGA. Una vista/pantalla que solo conoce al mediador,
// nunca a otra vista. Declara a qué eventos reacciona.
namespace LogiMarket.Application.Mediacion;

public interface IColega
{
    string Nombre { get; }
    IReadOnlyCollection<EventoVista> Escucha { get; }
    Task RefrescarAsync(EventoVista evento);
}
