// ROL: PATRÓN TRANSACTIONAL OUTBOX. El evento se guarda en la MISMA transacción que el negocio y se
// procesa después; si el proceso falla queda pendiente y se recupera al reiniciar (sin duplicar cobros).
namespace LogiMarket.Domain.Entities;

public class EventoOutbox
{
    public Guid Id { get; private set; }
    public string Tipo { get; private set; } = "";
    public string Payload { get; private set; } = "";
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaProcesado { get; private set; }
    public int Intentos { get; private set; }
    public string? UltimoError { get; private set; }

    private EventoOutbox() { }

    public EventoOutbox(Guid id, string tipo, string payload, DateTime fechaCreacion)
    {
        Id = id;
        Tipo = tipo;
        Payload = payload;
        FechaCreacion = fechaCreacion;
    }

    public void MarcarProcesado(DateTime fecha) { FechaProcesado = fecha; UltimoError = null; }

    public void RegistrarFallo(string error) { Intentos++; UltimoError = error; }
}
