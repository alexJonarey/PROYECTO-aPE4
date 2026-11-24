// ROL: DTO de salida de la confirmación (evita exponer entidades del dominio a la UI).
namespace LogiMarket.Application.Comandos;

public sealed record ConfirmacionPedidoDto(Guid PedidoId, string Numero, decimal Total, string ReferenciaPago, string Estado);
