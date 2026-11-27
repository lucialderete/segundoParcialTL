using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Interfaces;

public interface IUsuarioRepository
{
    Usuario? ValidarUsuario(string nombreUsuario, string clave);
}