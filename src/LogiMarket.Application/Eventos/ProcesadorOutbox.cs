// PATRÓN: Transactional Outbox (soporte de Observer).
// POR QUÉ: los eventos durables salen de la tabla Outbox DESPUÉS de confirmar la transacción. Si un
// notificador falla, el evento sigue pendiente (con contador de intentos) y se recupera al reiniciar el
// procesador; al tener éxito se marca procesado UNA sola vez. Nunca vuelve a tocar cobros ni stock.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Eventos;

public sealed class ProcesadorOutbox
{
    private readonly IOutboxRepositorio _outbox;
    private readonly IPublicadorEventos _publicador;
    private readonly IUnitOfWork _uow;
    private readonly IReloj _reloj;

    public ProcesadorOutbox(IOutboxRepositorio outbox, IPublicadorEventos publicador, IUnitOfWork uow, IReloj reloj)
    {
        _outbox = outbox; _publicador = publicador; _uow = uow; _reloj = reloj;
    }

    /// <returns>Cantidad de eventos procesados con éxito.</returns>
    public async Task<int> ProcesarPendientesAsync(int maximo = 50)
    {
        var pendientes = await _outbox.ObtenerPendientesAsync(maximo);
        var exitosos = 0;
        foreach (var e in pendientes)
        {
            try
            {
                var evento = SerializadorEventos.Deserializar(e.Tipo, e.Payload);
                await _publicador.PublicarAsync(evento);
                e.MarcarProcesado(_reloj.Ahora);
                exitosos++;
            }
            catch (Exception ex)
            {
                e.RegistrarFallo(ex.Message);
            }
            await _uow.GuardarCambiosAsync();
        }
        return exitosos;
    }

    /// <summary>Intenta procesar sin propagar errores: la operación de negocio ya está confirmada.</summary>
    public async Task<int> ProcesarSinFallarAsync()
    {
        try { return await ProcesarPendientesAsync(); }
        catch { return 0; }
    }
}
