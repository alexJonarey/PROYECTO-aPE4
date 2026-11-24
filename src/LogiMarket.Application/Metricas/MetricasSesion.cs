// PATRÓN: Singleton (creacional).
// POR QUÉ: los contadores de sesión deben ser UNA sola instancia compartida por todas las pantallas.
// Se logra con el contenedor DI (AddSingleton) en lugar de un campo estático, lo que sigue siendo
// probable y sustituible en pruebas. Es thread-safe (Interlocked + lock). La BD sigue siendo la fuente de verdad.
namespace LogiMarket.Application.Metricas;

public sealed class MetricasSesion
{
    private readonly object _candado = new();
    private int _pedidosPagados, _despachos, _devoluciones, _rechazos, _notificaciones;
    private decimal _totalVendido, _totalReembolsado;

    public int PedidosPagados => Volatile.Read(ref _pedidosPagados);
    public int Despachos => Volatile.Read(ref _despachos);
    public int Devoluciones => Volatile.Read(ref _devoluciones);
    public int ConfirmacionesRechazadas => Volatile.Read(ref _rechazos);
    public int Notificaciones => Volatile.Read(ref _notificaciones);
    public decimal TotalVendido { get { lock (_candado) return _totalVendido; } }
    public decimal TotalReembolsado { get { lock (_candado) return _totalReembolsado; } }

    public void RegistrarPedidoPagado(decimal total)
    {
        Interlocked.Increment(ref _pedidosPagados);
        lock (_candado) _totalVendido += total;
    }

    public void RegistrarDespacho() => Interlocked.Increment(ref _despachos);

    public void RegistrarDevolucion(decimal reembolso)
    {
        Interlocked.Increment(ref _devoluciones);
        lock (_candado) _totalReembolsado += reembolso;
    }

    public void RegistrarRechazo() => Interlocked.Increment(ref _rechazos);
    public void RegistrarNotificacion() => Interlocked.Increment(ref _notificaciones);
}
