using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Controllers;

public class PresupuestosController : Controller
{
    private readonly IPresupuestoRepository _presupuestoRepository;
    private readonly IProductoRepository _productoRepository;

    public PresupuestosController(IPresupuestoRepository presupuestoRepository, IProductoRepository productoRepository)
    {
        _presupuestoRepository = presupuestoRepository;
        _productoRepository = productoRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var presupuestos = _presupuestoRepository.GetAll();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var presupuesto = _presupuestoRepository.GetById(id);
        if (presupuesto == null) return NotFound();

        ViewBag.Productos = _productoRepository.GetAll();
        return View(presupuesto);
    }

    [HttpPost]
    public IActionResult AgregarProducto(int idPresupuesto, int idProducto, int cantidad)
    {
        if (cantidad > 0)
        {
            _presupuestoRepository.AgregarProducto(idPresupuesto, idProducto, cantidad);
        }
        return RedirectToAction(nameof(Details), new { id = idPresupuesto });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Presupuesto presupuesto)
    {
        _presupuestoRepository.Create(presupuesto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var presupuesto = _presupuestoRepository.GetById(id);
        if (presupuesto == null) return NotFound();
        return View(presupuesto);
    }

    [HttpPost]
    public IActionResult Edit(int id, Presupuesto presupuesto)
    {
        _presupuestoRepository.Update(id, presupuesto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var presupuesto = _presupuestoRepository.GetById(id);
        if (presupuesto == null) return NotFound();
        return View(presupuesto);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        _presupuestoRepository.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}