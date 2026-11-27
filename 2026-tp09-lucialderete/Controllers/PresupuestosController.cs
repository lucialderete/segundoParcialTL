using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;
using SistemaPresupuestos.ViewModels;

namespace SistemaPresupuestos.Controllers;

public class PresupuestosController : Controller
{
    private readonly IPresupuestoRepository _presupuestoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly ILogger<PresupuestosController> _logger;

    public PresupuestosController(
        IPresupuestoRepository presupuestoRepository,
        IProductoRepository productoRepository,
        ILogger<PresupuestosController> logger)
    {
        _presupuestoRepository = presupuestoRepository;
        _productoRepository = productoRepository;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            return View(_presupuestoRepository.GetAll());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        try
        {
            Presupuesto presupuesto = _presupuestoRepository.GetById(id);
            return View(presupuesto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpGet]
    public IActionResult Create() => View(new Presupuesto());

    [HttpPost]
    public IActionResult Create(Presupuesto presupuesto)
    {
        try
        {
            if (!ModelState.IsValid) return View(presupuesto);

            _presupuestoRepository.Create(presupuesto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        try
        {
            Presupuesto presupuesto = _presupuestoRepository.GetById(id);
            return View(presupuesto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpPost]
    public IActionResult Edit(int id, Presupuesto presupuesto)
    {
        try
        {
            if (!ModelState.IsValid) return View(presupuesto);

            _presupuestoRepository.Update(id, presupuesto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        try
        {
            Presupuesto presupuesto = _presupuestoRepository.GetById(id);
            return View(presupuesto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            _presupuestoRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpGet]
    public IActionResult AgregarProducto(int id)
    {
        try
        {
            var productos = _productoRepository.GetAll();
            var vm = new AgregarProductoViewModel
            {
                IdPresupuesto = id,
                ListaProductos = productos.Select(p => new SelectListItem($"{p.Descripcion} (${p.Precio})", p.IdProducto.ToString())).ToList()
            };
            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                vm.ListaProductos = _productoRepository.GetAll()
                    .Select(p => new SelectListItem($"{p.Descripcion} (${p.Precio})", p.IdProducto.ToString())).ToList();
                return View(vm);
            }

            _presupuestoRepository.AgregarProducto(vm.IdPresupuesto, vm.IdProducto!.Value, vm.Cantidad);
            return RedirectToAction(nameof(Details), new { id = vm.IdPresupuesto });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }
}