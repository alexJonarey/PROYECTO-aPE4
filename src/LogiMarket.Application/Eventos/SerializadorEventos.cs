// ROL: serialización JSON de eventos para la tabla Outbox (System.Text.Json, sin dependencias externas).
using System.Text.Json;

namespace LogiMarket.Application.Eventos;

public static class SerializadorEventos
{
    public static string Serializar(EventoNegocio evento) => JsonSerializer.Serialize(evento, evento.GetType());

    public static EventoNegocio Deserializar(string tipo, string json) => tipo switch
    {
        "PedidoPagado" => JsonSerializer.Deserialize<PedidoPagadoEvento>(json)!,
        "DespachoRegistrado" => JsonSerializer.Deserialize<DespachoRegistradoEvento>(json)!,
        "DevolucionAceptada" => JsonSerializer.Deserialize<DevolucionAceptadaEvento>(json)!,
        _ => throw new InvalidOperationException($"Tipo de evento desconocido: {tipo}")
    };
}
