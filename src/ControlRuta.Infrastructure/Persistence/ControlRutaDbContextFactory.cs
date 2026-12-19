using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ControlRuta.Infrastructure.Persistence;

/// <summary>Solo para las herramientas de EF (migraciones). Usa la variable CONTROLRUTA_CONNECTION si existe;
/// si no, una cadena local sin credenciales (crear migraciones no abre conexión).</summary>
public class ControlRutaDbContextFactory : IDesignTimeDbContextFactory<ControlRutaDbContext>
{
    public ControlRutaDbContext CreateDbContext(string[] args)
    {
        var cadena = Environment.GetEnvironmentVariable("CONTROLRUTA_CONNECTION")
                     ?? "Host=localhost;Database=controlruta_diseno";
        var opciones = new DbContextOptionsBuilder<ControlRutaDbContext>().UseNpgsql(cadena).Options;
        return new ControlRutaDbContext(opciones);
    }
}
