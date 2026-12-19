using ControlRuta.Infrastructure;
using ControlRuta.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    // Toda acción exige sesión salvo las marcadas con [AllowAnonymous].
    var politica = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    o.Filters.Add(new AuthorizeFilter(politica));
});
builder.Services.AddInfraestructura(builder.Configuration);
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Cuenta/IniciarSesion";
    o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(12);
});

var app = builder.Build();

// Uso: dotnet run --project src/ControlRuta.Web -- crear-admin correo@ejemplo.com
// La contraseña se lee de CONTROLRUTA_ADMIN_PASSWORD (nunca de un archivo del repo).
if (args.Length >= 2 && args[0] == "crear-admin")
{
    var contrasena = Environment.GetEnvironmentVariable("CONTROLRUTA_ADMIN_PASSWORD");
    if (string.IsNullOrEmpty(contrasena))
    {
        Console.Error.WriteLine("Define la variable de entorno CONTROLRUTA_ADMIN_PASSWORD.");
        return 1;
    }
    using var alcance = app.Services.CreateScope();
    var resultado = await alcance.ServiceProvider.GetRequiredService<CreadorAdministrador>()
        .CrearAsync(args[1], contrasena);
    if (resultado.Succeeded) { Console.WriteLine("Administrador creado."); return 0; }
    foreach (var e in resultado.Errors) Console.Error.WriteLine(e.Description);
    return 1;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
return 0;

// Necesario para que las pruebas de integración (WebApplicationFactory) vean el punto de entrada.
public partial class Program { }
