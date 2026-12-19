using ControlRuta.Domain.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControlRuta.Infrastructure.Persistence.Configurations;

public class MicroConfiguration : IEntityTypeConfiguration<Micro>
{
    public void Configure(EntityTypeBuilder<Micro> b)
    {
        b.ToTable("Micros");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Placa).HasMaxLength(Micro.LongitudMaximaPlaca).IsRequired();
        b.Property(x => x.Alias).HasMaxLength(Micro.LongitudMaximaAlias).IsRequired();
        b.HasIndex(x => x.Placa).IsUnique();
        // Una ruta con micros no se puede borrar: evita perder el historial por accidente.
        b.HasOne<Ruta>().WithMany().HasForeignKey(x => x.RutaId).OnDelete(DeleteBehavior.Restrict);
    }
}
