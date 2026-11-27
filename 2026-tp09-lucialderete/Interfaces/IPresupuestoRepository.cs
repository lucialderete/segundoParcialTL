using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Interfaces;

public interface IPresupuestoRepository
{
    List<Presupuesto> GetAll();
    Presupuesto GetById(int id);
    void Create(Presupuesto presupuesto);
    void Update(int id, Presupuesto presupuesto);
    void Delete(int id);
    void AgregarProducto(int idPresupuesto, int idProducto, int cantidad);
}

// tp8 punto 2a