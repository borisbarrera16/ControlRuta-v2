using System.Net;
using System.Text.RegularExpressions;
using ControlRuta.Infrastructure.Identity;
using ControlRuta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ControlRuta.Web.Tests;

/// <summary>Pruebas de la web contra PostgreSQL real (base temporal). Se omiten sin CONTROLRUTA_TEST_CONNECTION.</summary>
public sealed class LoginTests : IAsyncLifetime
{
    private const string Correo = "admin@prueba.local";
    private const string Contrasena = "Prueba-Segura-123"; // solo para pruebas, base temporal
    private static readonly string? Base = Environment.GetEnvironmentVariable("CONTROLRUTA_TEST_CONNECTION");
    private readonly string _bd = "cr_web_" + Guid.NewGuid().ToString("N");
    private WebApplicationFactory<Program>? _fabrica;

    public async Task InitializeAsync()
    {
        if (Base is null) return;
        var cadena = new Npgsql.NpgsqlConnectionStringBuilder(Base) { Database = _bd }.ConnectionString;
        Environment.SetEnvironmentVariable("ConnectionStrings__ControlRuta", cadena);
        _fabrica = new WebApplicationFactory<Program>();
        using var alcance = _fabrica.Services.CreateScope();
        await alcance.ServiceProvider.GetRequiredService<ControlRutaDbContext>().Database.MigrateAsync();
        var r = await alcance.ServiceProvider.GetRequiredService<CreadorAdministrador>().CrearAsync(Correo, Contrasena);
        Assert.True(r.Succeeded);
    }

    public async Task DisposeAsync()
    {
        if (_fabrica is null) return;
        using (var alcance = _fabrica.Services.CreateScope())
            await alcance.ServiceProvider.GetRequiredService<ControlRutaDbContext>().Database.EnsureDeletedAsync();
        _fabrica.Dispose();
        Environment.SetEnvironmentVariable("ConnectionStrings__ControlRuta", null);
    }

    private HttpClient Cliente() =>
        _fabrica!.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private static async Task<string> TokenAsync(HttpClient c, string url)
    {
        var html = await c.GetStringAsync(url);
        return Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> EntrarAsync(HttpClient c, string correo, string contrasena, string? retorno = null)
    {
        var token = await TokenAsync(c, "/Cuenta/IniciarSesion");
        return await c.PostAsync("/Cuenta/IniciarSesion", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Correo"] = correo, ["Contrasena"] = contrasena,
            ["UrlRetorno"] = retorno ?? "", ["__RequestVerificationToken"] = token,
        }));
    }

    [FactSiHayBd]
    public async Task Sin_sesion_redirige_al_login()
    {
        var r = await Cliente().GetAsync("/Programacion");
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Cuenta/IniciarSesion", r.Headers.Location!.ToString());
    }

    [FactSiHayBd]
    public async Task Contrasena_incorrecta_no_inicia_sesion_y_no_revela_nada()
    {
        var c = Cliente();
        var r = await EntrarAsync(c, Correo, "incorrecta-123456");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("Correo o contraseña incorrectos", System.Net.WebUtility.HtmlDecode(await r.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.Redirect, (await c.GetAsync("/Programacion")).StatusCode);
    }

    [FactSiHayBd]
    public async Task Inicio_de_sesion_correcto_permite_ver_la_programacion()
    {
        var c = Cliente();
        var r = await EntrarAsync(c, Correo, Contrasena);
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/Programacion")).StatusCode);
    }

    [FactSiHayBd]
    public async Task Url_de_retorno_externa_se_ignora()
    {
        var r = await EntrarAsync(Cliente(), Correo, Contrasena, "https://malicioso.example/");
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.DoesNotContain("malicioso", r.Headers.Location!.ToString());
    }

    [FactSiHayBd]
    public async Task Post_sin_token_antifalsificacion_se_rechaza()
    {
        var r = await Cliente().PostAsync("/Cuenta/IniciarSesion", new FormUrlEncodedContent(
            new Dictionary<string, string> { ["Correo"] = Correo, ["Contrasena"] = Contrasena }));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }

    [FactSiHayBd]
    public async Task Cinco_fallos_bloquean_la_cuenta_aunque_luego_se_use_la_clave_correcta()
    {
        var c = Cliente();
        for (var i = 0; i < 5; i++) await EntrarAsync(c, Correo, "incorrecta-123456");
        var r = await EntrarAsync(c, Correo, Contrasena);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("bloqueada", System.Net.WebUtility.HtmlDecode(await r.Content.ReadAsStringAsync()));
    }
}
