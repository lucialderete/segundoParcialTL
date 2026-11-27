using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaPresupuestos.ViewModels;

public class AgregarProductoViewModel
{
    public int IdPresupuesto { get; set; }

    [Required(ErrorMessage = "Seleccione un producto.")]
    public int? IdProducto { get; set; }

    [Required(ErrorMessage = "Ingrese la cantidad.")]
    [Range(1, 1000, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public int Cantidad { get; set; } = 1;

    public List<SelectListItem> ListaProductos { get; set; } = [];
}