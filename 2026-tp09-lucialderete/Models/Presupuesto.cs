using System.ComponentModel.DataAnnotations;

namespace SistemaPresupuestos.Models;

public class Presupuesto
{
    public int IdPresupuesto { get; set; }

    [Required(ErrorMessage = "El nombre del destinatario es obligatorio.")]
    public string NombreDestinatario { get; set; } = "";

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public List<PresupuestoDetalle> Detalle { get; set; } = [];

    public int MontoPresupuesto() => Detalle.Sum(d => d.Subtotal);
    public decimal MontoPresupuestoConIva() => MontoPresupuesto() * 1.21m;
    public int CantidadProductos() => Detalle.Sum(d => d.Cantidad);
}