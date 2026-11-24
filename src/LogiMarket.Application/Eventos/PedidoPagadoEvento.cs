// ROL: evento "PedidoPagado": se guarda en el Outbox dentro de la transacción del cobro.
namespace LogiMarket.Application.Eventos;

public sealed record PedidoPagadoEvento : EventoNegocio
{
    public override string Tipo => "PedidoPagado";
    public Guid PedidoId { get; init; }
    public string Numero { get; init; } = "";
    public string Cliente { get; init; } = "";
    public string Contacto { get; init; } = "";
    public decimal Total { get; init; }
}
