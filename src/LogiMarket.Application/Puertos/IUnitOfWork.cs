// PATRÓN: Unit of Work (arquitectura). Puerto implementado en Infrastructure por el DbContext real
// y una transacción de base de datos (no es una clase vacía).
// POR QUÉ: agrupa stock + pedido + pago + Outbox en UNA transacción atómica.
namespace LogiMarket.Application.Puertos;

public interface IUnitOfWork
{
    Task<T> EjecutarEnTransaccionAsync<T>(Func<Task<T>> operacion);
    Task GuardarCambiosAsync();
}
