// ROL: evento "DespachoRegistrado".
namespace LogiMarket.Application.Eventos;

public sealed record DespachoRegistradoEvento : EventoNegocio
{
    public override string Tipo => "DespachoRegistrado";
    public Guid PedidoId { get; init; }
    public string Numero { get; init; } = "";
    public string Cliente { get; init; } = "";
    public string Contacto { get; init; } = "";
    public string Guia { get; init; } = "";
}
