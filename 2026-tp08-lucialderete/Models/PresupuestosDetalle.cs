namespace SistemaPresupuestos.Models
{
    public class PresupuestosDetalle
    {
        public Producto Producto{get;set;} = new Producto();
        public int Cantidad{get;set;}
    }
}