namespace ControlRuta.Domain.Catalogos;

/// <summary>Micro (unidad) asignado a una ruta. La placa es única; el alias es el nombre con que lo conoce el despacho.</summary>
public sealed class Micro
{
    public const int LongitudMaximaPlaca = 20;
    public const int LongitudMaximaAlias = 50;

    public Guid Id { get; }
    public Guid RutaId { get; }
    public string Placa { get; }
    public string Alias { get; }

    public Micro(Guid id, Guid rutaId, string placa, string alias)
    {
        if (id == Guid.Empty) throw new ArgumentException("El identificador es obligatorio.", nameof(id));
        if (rutaId == Guid.Empty) throw new ArgumentException("La ruta es obligatoria.", nameof(rutaId));
        Id = id;
        RutaId = rutaId;
        // Se normaliza para que "mb  6535" y "MB 6535" sean la misma placa.
        Placa = string.Join(' ', Ruta.Validar(placa, LongitudMaximaPlaca, nameof(placa))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
        Alias = Ruta.Validar(alias, LongitudMaximaAlias, nameof(alias));
    }
}
