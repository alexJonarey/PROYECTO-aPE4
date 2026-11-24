// ROL: mapeo Fluent de la entidad Devolucion (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class DevolucionConfiguracion : IEntityTypeConfiguration<Devolucion>
{
    public void Configure(EntityTypeBuilder<Devolucion> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Devoluciones");
        b.Property(x => x.Motivo).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.PedidoId).IsUnique();   // devolución única por pedido
        b.HasOne<Pedido>().WithMany().HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Restrict);
    }
}
