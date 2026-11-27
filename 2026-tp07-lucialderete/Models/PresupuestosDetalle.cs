namespace Tienda.Models
{
    public class PresupuestosDetalle
    {
        public Productos Producto{get;set;} = new Productos();
        public int Cantidad{get;set;}
    }
}