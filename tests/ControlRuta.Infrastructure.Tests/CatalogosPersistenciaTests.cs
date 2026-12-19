using ControlRuta.Domain.Catalogos;
using ControlRuta.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ControlRuta.Infrastructure.Tests;

/// <summary>Pruebas contra PostgreSQL real. Se omiten si CONTROLRUTA_TEST_CONNECTION no está definida.
/// Cada prueba crea su propia base y la borra al terminar.</summary>
public sealed class CatalogosPersistenciaTests : IAsyncLifetime
{
    private static readonly string? Base = Environment.GetEnvironmentVariable("CONTROLRUTA_TEST_CONNECTION");
    private readonly string _nombreBd = "cr_test_" + Guid.NewGuid().ToString("N");

    private ControlRutaDbContext Crear()
    {
        var b = new Npgsql.NpgsqlConnectionStringBuilder(Base!) { Database = _nombreBd };
        return new ControlRutaDbContext(new DbContextOptionsBuilder<ControlRutaDbContext>().UseNpgsql(b.ConnectionString).Options);
    }

    public async Task InitializeAsync()
    {
        if (Base is null) return;
        await using var db = Crear();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (Base is null) return;
        await using var db = Crear();
        await db.Database.EnsureDeletedAsync();
    }

    [FactSiHayBd]
    public async Task Guarda_y_lee_ruta_con_micros()
    {
        var ruta = new Ruta(Guid.NewGuid(), "rut-001", "Dolores");
        await using (var db = Crear())
        {
            db.Rutas.Add(ruta);
            db.Micros.Add(new Micro(Guid.NewGuid(), ruta.Id, "mb 6535", "Sandro"));
            await db.SaveChangesAsync();
        }
        await using (var db = Crear())
        {
            var m = await db.Micros.SingleAsync();
            Assert.Equal("MB 6535", m.Placa);
            Assert.Equal(ruta.Id, m.RutaId);
        }
    }

    [FactSiHayBd]
    public async Task Rechaza_placa_duplicada()
    {
        var ruta = new Ruta(Guid.NewGuid(), "R1", "Ruta");
        await using var db = Crear();
        db.Rutas.Add(ruta);
        db.Micros.Add(new Micro(Guid.NewGuid(), ruta.Id, "MB 1", "A"));
        db.Micros.Add(new Micro(Guid.NewGuid(), ruta.Id, "mb  1", "B"));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [FactSiHayBd]
    public async Task No_permite_borrar_ruta_con_micros()
    {
        var ruta = new Ruta(Guid.NewGuid(), "R1", "Ruta");
        await using (var db = Crear())
        {
            db.Rutas.Add(ruta);
            db.Micros.Add(new Micro(Guid.NewGuid(), ruta.Id, "MB 1", "A"));
            await db.SaveChangesAsync();
        }
        await using (var db = Crear())
        {
            db.Rutas.Remove(await db.Rutas.SingleAsync());
            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        }
    }
}
