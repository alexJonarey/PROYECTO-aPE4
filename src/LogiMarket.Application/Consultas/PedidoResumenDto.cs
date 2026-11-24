// ROL: DTO de lectura (lado "query" de CQRS). Sobre él se evalúa el árbol del Interpreter.
namespace LogiMarket.Application.Consultas;

public sealed record PedidoResumenDto(Guid Id, string Numero, string Cliente, string Estado, string Entrega,
                                      decimal Subtotal, decimal Descuento, decimal Tarifa, decimal Total, DateTime Fecha, bool Devuelto);
