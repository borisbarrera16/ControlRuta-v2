namespace ControlRuta.Domain.Catalogos;

/// <summary>Ruta de transporte (p. ej. Dolores, Guacotecti, Los Llanitos).</summary>
public sealed class Ruta
{
    public const int LongitudMaximaCodigo = 20;
    public const int LongitudMaximaNombre = 100;

    public Guid Id { get; }
    public string Codigo { get; }
    public string Nombre { get; }

    public Ruta(Guid id, string codigo, string nombre)
    {
        if (id == Guid.Empty) throw new ArgumentException("El identificador es obligatorio.", nameof(id));
        Id = id;
        Codigo = Validar(codigo, LongitudMaximaCodigo, nameof(codigo)).ToUpperInvariant();
        Nombre = Validar(nombre, LongitudMaximaNombre, nameof(nombre));
    }

    internal static string Validar(string? valor, int maximo, string campo)
    {
        var limpio = valor?.Trim();
        if (string.IsNullOrEmpty(limpio))
            throw new ArgumentException("El valor es obligatorio.", campo);
        if (limpio.Length > maximo)
            throw new ArgumentException($"No puede superar {maximo} caracteres.", campo);
        return limpio;
    }
}
