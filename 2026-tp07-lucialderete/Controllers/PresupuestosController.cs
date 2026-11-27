using Microsoft.AspNetCore.Mvc;
using Tienda.Models;
using Tienda.Repositorios;

namespace Tienda.Controllers
{
    [ApiController]
    [Route("api/Presupuesto")]
    public class PresupuestosController : ControllerBase
    {
        private readonly PresupuestosRepository _presupuestosRepository;

        public PresupuestosController()
        {
            _presupuestosRepository = new PresupuestosRepository();
        }

        [HttpPost]
        public ActionResult<string> AltaPresupuesto([FromBody] Presupuestos nuevoPresupuesto)
        {
            _presupuestosRepository.Alta(nuevoPresupuesto);
            return Ok("Presupuesto creado exitosamente.");
        }

        [HttpPost("{id}/ProductoDetalle")]
        public ActionResult AgregarProductoDetalle(int id, [FromQuery] int idProducto, [FromQuery] int cantidad)
        {
            var presupuesto = _presupuestosRepository.GetById(id);
            if (presupuesto == null)
                return NotFound($"No se encontró el presupuesto con ID {id}.");

            _presupuestosRepository.AgregarProductoDetalle(id, idProducto, cantidad);
            return Ok("Producto agregado al presupuesto exitosamente.");
        }

        [HttpGet("{id}")]
        public ActionResult<Presupuestos> GetPresupuestoById(int id)
        {
            var presupuesto = _presupuestosRepository.GetById(id);
            if (presupuesto == null)
                return NotFound($"No se encontró el presupuesto con ID {id}.");

            return Ok(presupuesto);
        }

        [HttpGet]
        public ActionResult<List<Presupuestos>> GetPresupuestos()
        {
            var lista = _presupuestosRepository.GetAll();
            return Ok(lista);
        }

        [HttpDelete("{id}")]
        public ActionResult DeletePresupuesto(int id)
        {
            bool eliminado = _presupuestosRepository.Eliminar(id);
            if (eliminado)
                return NoContent();
            else
                return NotFound($"No se encontró el presupuesto con ID {id} para eliminar.");
        }
    }
}