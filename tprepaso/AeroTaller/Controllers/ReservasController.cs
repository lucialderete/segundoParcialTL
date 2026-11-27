using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[RequiereLogin]
public class ReservasController(
    IReservaRepository reservas,
    IVueloRepository vuelos,
    IPasajeroRepository pasajeros,
    IEquipajeRepository equipajes,
    IReservaService reservaService) : Controller
{
    public IActionResult Index(EstadoReserva? estado)
    {
        var modelo = new ReservaIndexViewModel
        {
            Estado = estado,
            Reservas = reservas.Listar(estado).Select(r => new ReservaListadoViewModel(r)).ToList()
        };
        return View(modelo);
    }

    public IActionResult Detalle(int id)
    {
        Reserva? reserva = reservas.Obtener(id);
        if (reserva is null) return NotFound();

        var modelo = new ReservaDetalleViewModel(reserva, equipajes.ListarPorReserva(id));
        return View(modelo);
    }

    [HttpGet]
    public IActionResult Crear(int? vueloId, string? asiento)
    {
        var modelo = new ReservaCrearViewModel { VueloId = vueloId, Asiento = asiento ?? "" };
        CargarListas(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(ReservaCrearViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            CargarListas(modelo);
            return View(modelo);
        }

        try
        {
            Reserva reserva = reservaService.Reservar(modelo.VueloId!.Value, modelo.PasajeroId!.Value, modelo.Asiento);
            TempData["Mensaje"] = $"Reserva confirmada: {reserva.Vuelo.Numero}, asiento {reserva.Asiento}.";
            return RedirectToAction("Detalle", "Vuelos", new { id = reserva.Vuelo.Id });
        }
        catch (ReglaDeNegocioException ex)
        {
            ModelState.AddModelError(ex.Campo, ex.Message);
            CargarListas(modelo);
            return View(modelo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancelar(int id)
    {
        try
        {
            reservaService.Cancelar(id);
            TempData["Mensaje"] = "Reserva cancelada.";
        }
        catch (ReglaDeNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private void CargarListas(ReservaCrearViewModel modelo)
    {
        modelo.Vuelos = vuelos.Listar()
            .Where(v => !v.YaSalio)
            .Select(v => new SelectListItem($"{v.Numero} · {v.Origen.Codigo} → {v.Destino.Codigo} · {v.Salida:dd/MM HH:mm}", v.Id.ToString()))
            .ToList();
        modelo.Pasajeros = pasajeros.Listar()
            .Select(p => new SelectListItem($"{p.Nombre} ({p.Dni})", p.Id.ToString()))
            .ToList();
    }
}