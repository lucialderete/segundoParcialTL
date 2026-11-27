using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;
using SistemaPresupuestos.Filtros;

namespace SistemaPresupuestos.Controllers;

public class ProductosController : Controller
{
    private readonly IProductoRepository _productoRepository;
    private readonly ILogger<ProductosController> _logger;

    public ProductosController(IProductoRepository productoRepository, ILogger<ProductosController> logger)
    {
        _productoRepository = productoRepository;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            List<Producto> productos = _productoRepository.GetAll();
            return View(productos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [SoloAdmin]
    [HttpGet]
    public IActionResult Create() => View(new Producto());

    [SoloAdmin]
    [HttpPost]
    public IActionResult Create(Producto producto)
    {
        try
        {
            if (!ModelState.IsValid) return View(producto);

            _productoRepository.Create(producto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }
    [SoloAdmin]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        try
        {
            // Si id no existe, GetById dispara excepción y va al catch
            Producto producto = _productoRepository.GetById(id);
            return View(producto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }
    [SoloAdmin]
    [HttpPost]
    public IActionResult Edit(int id, Producto producto)
    {
        try
        {
            if (!ModelState.IsValid) return View(producto);

            _productoRepository.Update(id, producto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [SoloAdmin]
    [HttpGet]
    public IActionResult Delete(int id)
    {
        try
        {
            Producto producto = _productoRepository.GetById(id);
            return View(producto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }
    [SoloAdmin]
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            _productoRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }
}