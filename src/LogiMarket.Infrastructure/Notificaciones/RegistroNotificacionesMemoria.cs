// ROL: bandeja de salida simulada (en memoria, thread-safe). Es la evidencia de qué notificador
// concreto envió cada aviso.
using System.Collections.Concurrent;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Notificaciones;

public sealed class RegistroNotificacionesMemoria : IRegistroNotificaciones
{
    private readonly ConcurrentQueue<RegistroNotificacion> _cola = new();

    public void Registrar(MedioNotificacion medio, string destinatario, string asunto, string mensaje) =>
        _cola.Enqueue(new RegistroNotificacion(DateTime.UtcNow, medio, destinatario, asunto, mensaje));

    public IReadOnlyList<RegistroNotificacion> Obtener() => _cola.ToList();
}
