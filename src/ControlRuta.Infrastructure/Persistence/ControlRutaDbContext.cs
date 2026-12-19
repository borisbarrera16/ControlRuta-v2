using ControlRuta.Domain.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ControlRuta.Infrastructure.Persistence;

public class ControlRutaDbContext(DbContextOptions<ControlRutaDbContext> options) : DbContext(options)
{
    public DbSet<Ruta> Rutas => Set<Ruta>();
    public DbSet<Micro> Micros => Set<Micro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlRutaDbContext).Assembly);
}
