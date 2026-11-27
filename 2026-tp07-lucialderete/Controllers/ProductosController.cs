using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;

namespace Tienda.Controllers
{
    [ApiController]
    [Route("api/Producto")]
    public class ProductosController : ControllerBase
    {
        private readonly ProductosRepository _productoRepository;

        public ProductosController()
        {
            _productoRepository = new ProductosRepository();
        }

        [HttpPost]
        public ActionResult<string> AltaProducto([FromBody] Productos nuevoProducto)
        {
            _productoRepository.Alta(nuevoProducto);
            return Ok("Producto dado de alta exitosamente");
        }

        [HttpPut("{id}")]
        public ActionResult ModificarProducto(int id, [FromBody] Productos producto)
        {
            bool modificado = _productoRepository.Modificar(id, producto);
            if (!modificado)
            {
                return NotFound($"No se encontro el producto con id {id}");
            }
            return Ok("producto modificado");
        }

        [HttpGet]
        public ActionResult<List<Productos>> GetProductos()
        {
            var listProductos = _productoRepository.GetAll();
            return Ok(listProductos);
        }

        [HttpGet("{id}")]
        public ActionResult<Productos> GetProductoById(int id)
        {
            var producto = _productoRepository.GetById(id);
            if(producto == null)
            {
                return NotFound($"no se encontro el producto con id {id}");
            }
            return Ok(producto);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteProducto(int id)
        {
            bool eliminado = _productoRepository.Eliminar(id);
            if (eliminado)
            {
                return NoContent();
            }
            else
            {
                return NotFound($"no se encontro el producto con id {id} para eliminar");
            }
        }
    }

}