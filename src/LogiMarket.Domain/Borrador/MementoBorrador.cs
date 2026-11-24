// PATRÓN: Memento (comportamental) — la instantánea inmutable.
// POR QUÉ: guarda una copia profunda del borrador; sus datos son internos al Dominio para que
// solo el originante (PedidoBorrador) pueda leerlos (encapsulamiento).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Borrador;

public sealed class MementoBorrador
{
    internal MementoBorrador(Guid? clienteId, TipoEntrega entrega, IReadOnlyList<LineaBorrador> lineas)
    {
        ClienteId = clienteId; Entrega = entrega; Lineas = lineas;
    }

    internal Guid? ClienteId { get; }
    internal TipoEntrega Entrega { get; }
    internal IReadOnlyList<LineaBorrador> Lineas { get; }
}
