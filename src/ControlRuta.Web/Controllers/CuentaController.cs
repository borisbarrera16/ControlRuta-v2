using ControlRuta.Web.Models.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ControlRuta.Web.Controllers;

public class CuentaController(SignInManager<IdentityUser> signIn) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult IniciarSesion(string? urlRetorno = null) =>
        View(new IniciarSesionViewModel { UrlRetorno = urlRetorno });

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarSesion(IniciarSesionViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var resultado = await signIn.PasswordSignInAsync(modelo.Correo.Trim(), modelo.Contrasena,
            isPersistent: false, lockoutOnFailure: true);
        if (resultado.Succeeded)
            // Solo se redirige a rutas locales: evita el open redirect.
            return !string.IsNullOrEmpty(modelo.UrlRetorno) && Url.IsLocalUrl(modelo.UrlRetorno)
                ? LocalRedirect(modelo.UrlRetorno)
                : RedirectToAction("Index", "Home");

        // Mensaje único: no revela si el correo existe.
        ModelState.AddModelError("", resultado.IsLockedOut
            ? "Cuenta bloqueada temporalmente por intentos fallidos. Intenta más tarde."
            : "Correo o contraseña incorrectos.");
        modelo.Contrasena = "";
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(IniciarSesion));
    }

    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();
}
