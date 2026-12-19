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
