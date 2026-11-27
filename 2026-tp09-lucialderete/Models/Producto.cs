using System.ComponentModel.DataAnnotations;

namespace SistemaPresupuestos.Models;

public class Producto
{
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public int Precio { get; set; }
}