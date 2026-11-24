// ROL: mapeo Fluent de la entidad KitComponente (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class KitComponenteConfiguracion : IEntityTypeConfiguration<KitComponente>
{
    public void Configure(EntityTypeBuilder<KitComponente> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("KitComponentes");
        b.HasOne<Producto>().WithMany().HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Kit>().WithMany().HasForeignKey(x => x.KitHijoId).OnDelete(DeleteBehavior.Restrict);
    }
}
