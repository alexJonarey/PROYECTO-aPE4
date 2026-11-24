// ROL: mapeo Fluent de la entidad Cliente (claves, relaciones, índices únicos, conversiones). Mantiene el
// Dominio libre de atributos de EF Core.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogiMarket.Infrastructure.Persistencia.Configuraciones;

public sealed class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.ToTable("Clientes");
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
        b.Property(x => x.Email).HasMaxLength(120);
        b.Property(x => x.Telefono).HasMaxLength(40);
        b.Property(x => x.Categoria).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.Nombre);
    }
}
