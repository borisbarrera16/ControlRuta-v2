using ControlRuta.Application.Seguridad;
using Microsoft.AspNetCore.Identity;

namespace ControlRuta.Infrastructure.Identity;

/// <summary>Crea los roles y el primer administrador. La contraseña nunca se guarda en el repo:
/// la recibe quien llama (variable de entorno en el comando de la app).</summary>
public class CreadorAdministrador(UserManager<IdentityUser> usuarios, RoleManager<IdentityRole> roles)
{
    public async Task<IdentityResult> CrearAsync(string correo, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(correo)) throw new ArgumentException("El correo es obligatorio.", nameof(correo));

        foreach (var rol in RolesAplicacion.Todos)
            if (!await roles.RoleExistsAsync(rol))
            {
                var r = await roles.CreateAsync(new IdentityRole(rol));
                if (!r.Succeeded) return r;
            }

        var existente = await usuarios.FindByEmailAsync(correo);
        if (existente is not null)
            return IdentityResult.Failed(new IdentityError { Code = "Existe", Description = "Ya existe un usuario con ese correo." });

        var usuario = new IdentityUser { UserName = correo.Trim(), Email = correo.Trim(), EmailConfirmed = true };
        var creado = await usuarios.CreateAsync(usuario, contrasena);
        if (!creado.Succeeded) return creado;
        return await usuarios.AddToRoleAsync(usuario, RolesAplicacion.Admin);
    }
}
