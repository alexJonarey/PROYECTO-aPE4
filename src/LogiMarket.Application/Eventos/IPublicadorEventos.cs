// PATRÓN: Observer — contrato del sujeto/publicador.
namespace LogiMarket.Application.Eventos;

public interface IPublicadorEventos
{
    void Suscribir(IObservadorEvento observador);
    Task PublicarAsync(EventoNegocio evento);
}
