using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Controllers;

public class ProductosController : Controller
{
    private readonly IProductoRepository _productoRepository;

    public ProductosController(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _productoRepository.GetAll();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var producto = _productoRepository.GetById(id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Producto producto)
    {
        _productoRepository.Create(producto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var producto = _productoRepository.GetById(id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpPost]
    public IActionResult Edit(int id, Producto producto)
    {
        _productoRepository.Update(id, producto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = _productoRepository.GetById(id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        _productoRepository.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}