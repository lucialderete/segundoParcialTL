using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public class HomeController(IVueloRepository vuelos) : Controller
{
    public IActionResult Index()
    {
        List<OcupacionVuelo> ocupacion = vuelos.ListarOcupacion();
        return View(ocupacion);
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel(Activity.Current?.Id ?? HttpContext.TraceIdentifier));
    }
}