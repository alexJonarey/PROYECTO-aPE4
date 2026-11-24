// ROL: mapeo Fluent de la entidad PedidoDetalleComponente (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class PedidoDetalleComponenteConfiguracion : IEntityTypeConfiguration<PedidoDetalleComponente>
{
    public void Configure(EntityTypeBuilder<PedidoDetalleComponente> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("PedidoDetalleComponentes");   // instantánea de SKU/cantidad/precio
    }
}
