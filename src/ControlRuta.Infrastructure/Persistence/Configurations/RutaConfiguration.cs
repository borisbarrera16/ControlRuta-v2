using ControlRuta.Domain.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControlRuta.Infrastructure.Persistence.Configurations;

public class RutaConfiguration : IEntityTypeConfiguration<Ruta>
{
    public void Configure(EntityTypeBuilder<Ruta> b)
    {
        b.ToTable("Rutas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Codigo).HasMaxLength(Ruta.LongitudMaximaCodigo).IsRequired();
        b.Property(x => x.Nombre).HasMaxLength(Ruta.LongitudMaximaNombre).IsRequired();
        b.HasIndex(x => x.Codigo).IsUnique();
    }
}
