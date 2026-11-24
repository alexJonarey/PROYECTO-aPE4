// ROL: mapeo Fluent de la entidad Kit (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class KitConfiguracion : IEntityTypeConfiguration<Kit>
{
    public void Configure(EntityTypeBuilder<Kit> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Kits");
        b.Property(x => x.Sku).IsRequired().HasMaxLength(40);
        b.HasIndex(x => x.Sku).IsUnique();
        b.HasMany(x => x.Componentes).WithOne().HasForeignKey(c => c.KitId).OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Componentes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
