namespace SistemaPresupuestos.Models;

public class PresupuestoDetalle
{
    public Producto Producto { get; set; } = new();
    public int Cantidad { get; set; }
    public int Subtotal => Producto.Precio * Cantidad;
}