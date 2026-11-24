// ROL: mapeo Fluent de la entidad EventoOutbox (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class EventoOutboxConfiguracion : IEntityTypeConfiguration<EventoOutbox>
{
    public void Configure(EntityTypeBuilder<EventoOutbox> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("EventosOutbox");
        b.Property(x => x.Tipo).IsRequired().HasMaxLength(60);
        b.HasIndex(x => x.FechaProcesado);
    }
}
