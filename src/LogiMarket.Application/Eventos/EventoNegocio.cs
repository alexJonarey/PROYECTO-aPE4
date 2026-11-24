// ROL: evento de negocio base (inmutable). Cada evento tiene un Id para evitar procesarlo dos veces.
namespace LogiMarket.Application.Eventos;

public abstract record EventoNegocio
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Fecha { get; init; } = DateTime.UtcNow;
    public abstract string Tipo { get; }
}
