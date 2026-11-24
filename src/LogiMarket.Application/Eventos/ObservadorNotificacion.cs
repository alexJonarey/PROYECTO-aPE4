// PATRÓN: Observer — suscriptor #3: envía el aviso al cliente. NO crea notificadores concretos:
// los obtiene del Factory Method a través de ProveedorNotificador.
using LogiMarket.Application.Metricas;
using LogiMarket.Application.Notificaciones;

namespace LogiMarket.Application.Eventos;

public sealed class ObservadorNotificacion : IObservadorEvento
{
    private readonly ProveedorNotificador _proveedor;
    private readonly MetricasSesion _metricas;
    private readonly ControlDuplicadosEventos _control = new();

    public ObservadorNotificacion(ProveedorNotificador proveedor, MetricasSesion metricas)
    {
        _proveedor = proveedor; _metricas = metricas;
    }

    public string Nombre => "Notificacion";

    public async Task ManejarAsync(EventoNegocio evento)
    {
        if (_control.YaProcesado(evento.Id)) return;
        var aviso = evento switch
        {
            PedidoPagadoEvento p => new AvisoNotificacion(p.Contacto, $"Pago confirmado {p.Numero}", $"Hola {p.Cliente}, recibimos tu pago de USD {p.Total:0.00}."),
            DespachoRegistradoEvento d => new AvisoNotificacion(d.Contacto, $"Pedido despachado {d.Numero}", $"Hola {d.Cliente}, tu pedido salió con la guía {d.Guia}."),
            DevolucionAceptadaEvento v => new AvisoNotificacion(v.Contacto, $"Devolución aceptada {v.Numero}", $"Hola {v.Cliente}, tu reembolso de USD {v.Reembolso:0.00} fue registrado."),
            _ => null
        };
        if (aviso is null) { _control.Marcar(evento.Id); return; }
        await _proveedor.Obtener().NotificarAsync(aviso);
        _metricas.RegistrarNotificacion();
        _control.Marcar(evento.Id);
    }
}
