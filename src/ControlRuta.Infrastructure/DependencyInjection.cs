using ControlRuta.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ControlRuta.Infrastructure;

public static class DependencyInjection
{
    public const string NombreCadena = "ControlRuta";

    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuracion)
    {
        var cadena = configuracion.GetConnectionString(NombreCadena);
        if (string.IsNullOrWhiteSpace(cadena))
            throw new InvalidOperationException(
                $"Falta la cadena de conexión 'ConnectionStrings:{NombreCadena}'. Guárdala en user-secrets (ver README).");
        services.AddDbContext<ControlRutaDbContext>(o => o.UseNpgsql(cadena));
        return services;
    }
}
