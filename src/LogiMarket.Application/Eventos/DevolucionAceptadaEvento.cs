// ROL: evento "DevolucionAceptada".
namespace LogiMarket.Application.Eventos;

public sealed record DevolucionAceptadaEvento : EventoNegocio
{
    public override string Tipo => "DevolucionAceptada";
    public Guid PedidoId { get; init; }
    public string Numero { get; init; } = "";
    public string Cliente { get; init; } = "";
    public string Contacto { get; init; } = "";
    public decimal Reembolso { get; init; }
}
