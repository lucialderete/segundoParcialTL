using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class VuelosController(
    IVueloRepository vuelos,
    IAeropuertoRepository aeropuertos,
    IReservaRepository reservas,
    IEquipajeRepository equipajes,
    IVueloService vueloService) : Controller
{
    public IActionResult Index(VueloIndexViewModel filtro)
    {
        List<Vuelo> encontrados = vuelos.Buscar(filtro.DestinoId, filtro.Desde);

        Dictionary<int, int> ocupados = vuelos.ListarOcupacion()
            .ToDictionary(o => o.VueloId, o => o.Ocupados);

        filtro.Resultados = encontrados
            .Select(v => new VueloListadoViewModel(v, ocupados.GetValueOrDefault(v.Id)))
            .ToList();
        filtro.Destinos = ListaDeAeropuertos();
        return View(filtro);
    }

    public IActionResult Detalle(int id)
    {
        Vuelo? vuelo = vuelos.Obtener(id);
        if (vuelo is null) return NotFound();

        var modelo = new VueloDetalleViewModel(
            vuelo,
            reservas.AsientosOcupados(id),
            equipajes.KilosEnBodegaPorVuelo(id));
        return View(modelo);
    }

    [HttpGet]
    [RequiereRol(Roles.Admin)]
    public IActionResult Crear() => View(new VueloCrearViewModel { Aeropuertos = ListaDeAeropuertos() });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequiereRol(Roles.Admin)]
    public IActionResult Crear(VueloCrearViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            modelo.Aeropuertos = ListaDeAeropuertos();
            return View(modelo);
        }

        try
        {
            int id = vueloService.Crear(
                modelo.Numero,
                modelo.OrigenId!.Value,
                modelo.DestinoId!.Value,
                modelo.Salida!.Value,
                modelo.DuracionMinutos!.Value,
                modelo.Filas!.Value,
                modelo.Precio!.Value);

            TempData["Mensaje"] = $"Vuelo {modelo.Numero.Trim().ToUpperInvariant()} creado.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaDeNegocioException ex)
        {
            ModelState.AddModelError(ex.Campo, ex.Message);
            modelo.Aeropuertos = ListaDeAeropuertos();
            return View(modelo);
        }
    }

    private List<SelectListItem> ListaDeAeropuertos() => aeropuertos.Listar()
        .Select(a => new SelectListItem($"{a.Ciudad} ({a.Codigo})", a.Id.ToString()))
        .ToList();
}