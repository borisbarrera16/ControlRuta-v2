# ControlRuta v2

Reconstrucción modular de ControlRuta. El repo anterior (`ControlRuta`) se conserva intacto con la marcación, GPS y QR.
Primer módulo: **Programación semanal**. Ver `REGLAS.md` y `docs/`.

## Estructura
- `src/ControlRuta.Domain`: reglas puras (sin EF ni reloj). Catálogos: `Ruta`, `Micro`.
- `src/ControlRuta.Application`, `src/ControlRuta.Infrastructure`: casos de uso y persistencia (módulo `Programacion` vacío por ahora).
- `src/ControlRuta.Web`: ASP.NET Core MVC.
- `tests/ControlRuta.Domain.Tests`: xUnit.

## Pasos en Visual Studio (menús en español)
1. **Archivo > Clonar repositorio…** y pega la URL del repo; elige `claude/project-thread-6ulsje` en la barra inferior (rama) para probar un PR.
2. Abre `ControlRuta.sln`. **Compilar > Compilar solución**.
3. **Prueba > Ejecutar todas las pruebas**.
4. Para ver la web: clic derecho en `ControlRuta.Web` > **Establecer como proyecto de inicio**, luego **Depurar > Iniciar sin depurar**.

Sin secretos en el repo. Regla de costos: solo servicios gratuitos (ver `REGLAS.md`).

## Base de datos (PostgreSQL)
La cadena de conexión **no** va en el repo. Guárdala en user-secrets:
1. Clic derecho en `ControlRuta.Web` > **Administrar secretos de usuario**.
2. Pega en el JSON: `{ "ConnectionStrings": { "ControlRuta": "<tu cadena de Neon o local>" } }` (usa una base nueva, distinta a la de ControlRuta v1).
3. Crear/actualizar las tablas: **Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes**, con proyecto predeterminado `ControlRuta.Infrastructure`, y ejecuta
   `$env:CONTROLRUTA_CONNECTION="<tu cadena>"; dotnet ef database update -p src/ControlRuta.Infrastructure`.
   (La variable solo vale en esa consola; no la guardes en archivos.)

Pruebas con base real: define `CONTROLRUTA_TEST_CONNECTION` (usuario con permiso para crear bases, p. ej. un PostgreSQL local). Sin ella, esas 3 pruebas se omiten con aviso. El CI las corre con un PostgreSQL de servicio.

## Primer administrador
Después de aplicar las migraciones, en la **Consola del Administrador de paquetes**:
`$env:CONTROLRUTA_ADMIN_PASSWORD="<contraseña de 10+ caracteres>"; dotnet run --project src/ControlRuta.Web -- crear-admin tu@correo.com`
La contraseña solo vive en esa sesión de consola; no se guarda en ningún archivo. Luego **Depurar > Iniciar sin depurar** y entra con ese correo. Roles definidos: Admin, Despacho, Motorista (por ahora solo se usa Admin).
