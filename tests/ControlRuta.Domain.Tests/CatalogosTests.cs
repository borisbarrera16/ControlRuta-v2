using ControlRuta.Domain.Catalogos;

namespace ControlRuta.Domain.Tests;

public class CatalogosTests
{
    [Fact]
    public void Ruta_normaliza_codigo_y_recorta_espacios()
    {
        var r = new Ruta(Guid.NewGuid(), " rut-001 ", " Dolores ");
        Assert.Equal("RUT-001", r.Codigo);
        Assert.Equal("Dolores", r.Nombre);
    }

    [Theory]
    [InlineData("", "x")]
    [InlineData("  ", "x")]
    [InlineData("A", "")]
    public void Ruta_rechaza_valores_vacios(string codigo, string nombre) =>
        Assert.Throws<ArgumentException>(() => new Ruta(Guid.NewGuid(), codigo, nombre));

    [Fact]
    public void Ruta_rechaza_id_vacio() =>
        Assert.Throws<ArgumentException>(() => new Ruta(Guid.Empty, "A", "B"));

    [Fact]
    public void Micro_normaliza_placa()
    {
        var m = new Micro(Guid.NewGuid(), Guid.NewGuid(), "mb   6535", "Sandro");
        Assert.Equal("MB 6535", m.Placa);
    }

    [Fact]
    public void Micro_exige_ruta() =>
        Assert.Throws<ArgumentException>(() => new Micro(Guid.NewGuid(), Guid.Empty, "MB 1", "X"));

    [Fact]
    public void Micro_rechaza_alias_demasiado_largo() =>
        Assert.Throws<ArgumentException>(() => new Micro(Guid.NewGuid(), Guid.NewGuid(), "MB 1", new string('a', 51)));
}
