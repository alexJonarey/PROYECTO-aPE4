// ROL: mapeo Fluent de la entidad Pedido (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class PedidoConfiguracion : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Pedidos");
        b.Property(x => x.Numero).IsRequired().HasMaxLength(40);
        b.Property(x => x.Entrega).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Version).IsConcurrencyToken();
        b.Ignore(x => x.UnidadesFisicas);
        b.HasIndex(x => x.Numero).IsUnique();
        b.HasIndex(x => x.ClienteId);
        b.HasIndex(x => x.Estado);
        b.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(x => x.Lineas).WithOne().HasForeignKey(d => d.PedidoId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Historial).WithOne().HasForeignKey(h => h.PedidoId).OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Lineas).UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Navigation(x => x.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
