namespace ControlRuta.Infrastructure.Tests;

/// <summary>Hecho que se omite (con aviso visible) cuando no hay PostgreSQL de pruebas configurado.</summary>
public sealed class FactSiHayBdAttribute : FactAttribute
{
    public FactSiHayBdAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CONTROLRUTA_TEST_CONNECTION")))
            Skip = "Define CONTROLRUTA_TEST_CONNECTION para correr esta prueba (ver README).";
    }
}
