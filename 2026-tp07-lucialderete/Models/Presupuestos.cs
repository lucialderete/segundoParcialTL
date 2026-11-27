namespace Tienda.Models
{
    public class Presupuestos
    {
        public int IdPresupuesto { get; set; }
        public string NombreDestinatario { get; set; } = string.Empty;
        public DateOnly FechaCreacion { get; set; }
        public List<PresupuestosDetalle> Detalle { get; set; } = new List<PresupuestosDetalle>();

        public float MontoPresupuesto()
        {
            return Detalle.Sum(d => d.Producto.Precio * d.Cantidad);
        }

        public float MontoPresupuestoConIva()
        {
            return MontoPresupuesto() * (1.21f);
        }

        public int CantidadProductos()
        {
            return Detalle.Sum(d => d.Cantidad);
        }



    }
}