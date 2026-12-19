using ControlRuta.Domain.Catalogos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ControlRuta.Infrastructure.Persistence;

public class ControlRutaDbContext(DbContextOptions<ControlRutaDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Ruta> Rutas => Set<Ruta>();
    public DbSet<Micro> Micros => Set<Micro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlRutaDbContext).Assembly);
    }
}
