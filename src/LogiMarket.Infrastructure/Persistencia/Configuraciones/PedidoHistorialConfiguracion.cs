// ROL: mapeo Fluent de la entidad PedidoHistorial (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class PedidoHistorialConfiguracion : IEntityTypeConfiguration<PedidoHistorial>
{
    public void Configure(EntityTypeBuilder<PedidoHistorial> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("PedidoHistorial");
        b.Property(x => x.EstadoAnterior).HasConversion<string>();
        b.Property(x => x.EstadoNuevo).HasConversion<string>();
    }
}
