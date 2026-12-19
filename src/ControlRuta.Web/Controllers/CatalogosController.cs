using Microsoft.AspNetCore.Mvc;

namespace ControlRuta.Web.Controllers;

/// <summary>Marcador: rutas y micros se administrarán aquí.</summary>
public class CatalogosController : Controller
{
    public IActionResult Index() => View();
}
