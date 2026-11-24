// PATRÓN: Observer (comportamental) — contrato del observador/suscriptor.
// POR QUÉ: notificaciones, métricas y auditoría reaccionan al mismo evento sin que el publicador los conozca.
namespace LogiMarket.Application.Eventos;

public interface IObservadorEvento
{
    string Nombre { get; }
    Task ManejarAsync(EventoNegocio evento);
}
