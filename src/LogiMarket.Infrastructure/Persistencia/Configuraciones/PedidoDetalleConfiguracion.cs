// ROL: mapeo Fluent de la entidad PedidoDetalle (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class PedidoDetalleConfiguracion : IEntityTypeConfiguration<PedidoDetalle>
{
    public void Configure(EntityTypeBuilder<PedidoDetalle> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("PedidoDetalles");
        b.Ignore(x => x.Subtotal);
        b.Ignore(x => x.UnidadesFisicas);
        b.HasMany(x => x.Componentes).WithOne().HasForeignKey(c => c.DetalleId).OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Componentes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
