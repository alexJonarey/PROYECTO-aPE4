// ROL: mapeo Fluent de la entidad Pago (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class PagoConfiguracion : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Pagos");
        b.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.Referencia).IsUnique();
        b.HasIndex(x => x.ClaveIdempotencia).IsUnique();   // evita cobros duplicados
        b.HasIndex(x => x.PedidoId).IsUnique();
        b.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);
    }
}
