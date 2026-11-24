// PATRÓN: Mediator — contrato del mediador.
namespace LogiMarket.Application.Mediacion;

public interface IMediador
{
    void Registrar(IColega colega);
    void Anular(IColega colega);
    Task NotificarAsync(IColega? emisor, EventoVista evento);
}
