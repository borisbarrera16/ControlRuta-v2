using ControlRuta.Infrastructure.Persistence;
using ControlRuta.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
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
        services.AddIdentity<IdentityUser, IdentityRole>(o =>
            {
                o.Password.RequiredLength = 10;
                o.User.RequireUniqueEmail = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddEntityFrameworkStores<ControlRutaDbContext>();
        services.AddScoped<CreadorAdministrador>();
        return services;
    }
}
