// ROL: datos de entrada de una devolución (motivo, si el producto está sin uso y la fecha de evaluación).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Devoluciones;

public sealed record SolicitudDevolucion(MotivoDevolucion Motivo, bool ProductoSinUso, DateTime Ahora, string Observacion = "");
