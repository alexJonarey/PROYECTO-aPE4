// ROL: salida pura del proceso de devolución: qué registrar, qué stock reintegrar y qué evento generar.
// El Dominio NO toca la BD: la capa Application aplica estos efectos dentro de una transacción.
using LogiMarket.Domain.Entities;

namespace LogiMarket.Domain.Devoluciones;

public sealed record ResultadoProcesoDevolucion(Devolucion Devolucion, IReadOnlyDictionary<string, int> ReintegroStock, decimal Reembolso, string EventoTipo);
