namespace ControlRuta.Application.Seguridad;

public static class RolesAplicacion
{
    public const string Admin = "Admin";
    public const string Despacho = "Despacho";
    public const string Motorista = "Motorista";

    public static readonly IReadOnlyList<string> Todos = [Admin, Despacho, Motorista];
}
