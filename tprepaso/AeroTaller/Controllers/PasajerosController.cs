using Microsoft.AspNetCore.Mvc;

[RequiereLogin]
public class PasajerosController(
    IPasajeroRepository pasajeros,
    IReservaRepository reservas,
    IPasajeroService pasajeroService) : Controller
{
    public IActionResult Index(string? buscar)
    {
        List<Pasajero> lista = string.IsNullOrWhiteSpace(buscar)
            ? pasajeros.Listar()
            : pasajeros.Buscar(buscar);

        ViewData["Buscar"] = buscar;
        return View(lista);
    }

    public IActionResult Detalle(int id)
    {
        Pasajero? pasajero = pasajeros.Obtener(id);
        if (pasajero is null) return NotFound();

        var modelo = new PasajeroDetalleViewModel(pasajero, reservas.ListarPorPasajero(id));
        return View(modelo);
    }

    [HttpGet]
    public IActionResult Crear() => View("Formulario", new PasajeroFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(PasajeroFormViewModel modelo)
    {
        if (!ModelState.IsValid) return View("Formulario", modelo);

        try
        {
            int id = pasajeroService.Registrar(modelo.APasajero());
            TempData["Mensaje"] = "Pasajero registrado.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaDeNegocioException ex)
        {
            ModelState.AddModelError(ex.Campo, ex.Message);
            return View("Formulario", modelo);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        Pasajero? pasajero = pasajeros.Obtener(id);
        if (pasajero is null) return NotFound();

        return View("Formulario", new PasajeroFormViewModel(pasajero));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, PasajeroFormViewModel modelo)
    {
        modelo.Id = id;
        if (!ModelState.IsValid) return View("Formulario", modelo);

        try
        {
            pasajeroService.Actualizar(modelo.APasajero());
            TempData["Mensaje"] = "Cambios guardados.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaDeNegocioException ex)
        {
            ModelState.AddModelError(ex.Campo, ex.Message);
            return View("Formulario", modelo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequiereRol(Roles.Admin)]
    public IActionResult Eliminar(int id)
    {
        try
        {
            pasajeroService.Eliminar(id);
            TempData["Mensaje"] = "Pasajero eliminado.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaDeNegocioException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}