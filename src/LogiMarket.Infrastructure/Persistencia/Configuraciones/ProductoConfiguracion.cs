// ROL: mapeo Fluent de la entidad Producto (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Productos");
        b.Property(x => x.Sku).IsRequired().HasMaxLength(40);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Version).IsConcurrencyToken();   // concurrencia optimista: evita sobreventa
        b.HasIndex(x => x.Sku).IsUnique();
        b.HasIndex(x => x.Nombre);
    }
}
