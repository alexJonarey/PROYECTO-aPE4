// ROL: DTO de seguimiento de una guía.
namespace LogiMarket.Application.Consultas;

public sealed record SeguimientoDto(string Guia, string Numero, string Estado, string Servicio, string Etiqueta, DateTime Estimada, DateTime? Entrega);
