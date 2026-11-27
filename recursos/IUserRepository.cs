using TP_repaso2025.Models;

namespace TP_repaso2025.Repository
{
    public interface IUserRepository
    {
        Usuario GetUser(string usuario, string contrasena);
    }
}