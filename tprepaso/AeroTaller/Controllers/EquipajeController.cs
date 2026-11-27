using Microsoft.AspNetCore.Mvc;

[RequiereLogin]
public class EquipajeController(
    IReservaRepository reservas,
    IEquipajeService equipajeService) : Controller
{
    [HttpGet]
    public IActionResult Crear(int reservaId)
    {
        Reserva? reserva = reservas.Obtener(reservaId);
        if (reserva is null) return NotFound();

        var modelo = new EquipajeCrearViewModel { ReservaId = reservaId };
        CargarDatosReserva(modelo, reserva);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(EquipajeCrearViewModel modelo)
    {
        Reserva? reserva = reservas.Obtener(modelo.ReservaId);
        if (reserva is null) return NotFound();

        if (!ModelState.IsValid)
        {
            CargarDatosReserva(modelo, reserva);
            return View(modelo);
        }

        try
        {
            equipajeService.Despachar(modelo.ReservaId, modelo.Tipo!.Value, modelo.PesoKg!.Value);
            TempData["Mensaje"] = "Equipaje despachado correctamente.";
            return RedirectToAction("Detalle", "Reservas", new { id = modelo.ReservaId });
        }
        catch (ReglaDeNegocioException ex)
        {
            ModelState.AddModelError(ex.Campo, ex.Message);
            CargarDatosReserva(modelo, reserva);
            return View(modelo);
        }
    }

    private static void CargarDatosReserva(EquipajeCrearViewModel modelo, Reserva reserva)
    {
        modelo.Vuelo = $"{reserva.Vuelo.Numero} · {reserva.Vuelo.Origen.Codigo} → {reserva.Vuelo.Destino.Codigo} ({reserva.Vuelo.Salida:dd/MM HH:mm})";
        modelo.Pasajero = $"{reserva.Pasajero.Nombre} ({reserva.Pasajero.Dni})";
        modelo.Asiento = reserva.Asiento;
    }
}