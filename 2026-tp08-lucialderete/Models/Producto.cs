namespace SistemaPresupuestos.Models
{
    public class Producto
    {
        public int IdProducto{get;set;}
        public string Descripcion{get;set;} = string.Empty;
        public float Precio{get;set;}
    }
}