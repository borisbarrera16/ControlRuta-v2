using Microsoft.AspNetCore.Mvc;

namespace ControlRuta.Web.Controllers;

/// <summary>Marcador del módulo 1. La pantalla real llega en las fases siguientes.</summary>
public class ProgramacionController : Controller
{
    public IActionResult Index() => View();
}
