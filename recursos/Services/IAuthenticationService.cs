namespace TP_repaso2025.Services
{
    public interface IAuthenticationService
    {
        bool HasAccesLevel(string rol);
        bool IsAuthenticated();
        bool Login(string username, string password);
        void Logout();
    }
}
