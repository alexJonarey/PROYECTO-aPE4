// ROL: fábrica auxiliar (DRY) que convierte un evento de negocio en la fila Outbox que se guarda
// dentro de la MISMA transacción que la operación.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Eventos;

public static class OutboxEventos
{
    public static EventoOutbox Crear(EventoNegocio evento, DateTime ahora) =>
        new(evento.Id, evento.Tipo, SerializadorEventos.Serializar(evento), ahora);

    public static string Contacto(Cliente? c) =>
        c is null ? "" : (string.IsNullOrWhiteSpace(c.Email) ? c.Telefono : c.Email);
}
