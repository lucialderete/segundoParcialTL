using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Interfaces;

public interface IProductoRepository
{
    List<Producto> GetAll();
    Producto GetById(int id);
    void Create(Producto producto);
    void Update(int id, Producto producto);
    void Delete(int id);
}

// tp8 puntoo 2a