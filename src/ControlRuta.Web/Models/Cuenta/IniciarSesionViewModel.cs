using System.ComponentModel.DataAnnotations;

namespace ControlRuta.Web.Models.Cuenta;

public class IniciarSesionViewModel
{
    [Required(ErrorMessage = "Escribe tu correo."), EmailAddress(ErrorMessage = "Correo no válido.")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Escribe tu contraseña."), DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = "";

    public string? UrlRetorno { get; set; }
}
