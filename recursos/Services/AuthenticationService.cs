using TP_repaso2025.Repository;
namespace TP_repaso2025.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthenticationService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }
        private ISession Sesion => _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException("HttpContext no esta disponible.");

        public bool Login(string username, string password)
        {
            var user = _userRepository.GetUser(username, password);
            if (user == null) return false;
            Sesion.SetString("Usuario", user.UserName);
            Sesion.SetString("Nombre", user.Nombre);
            Sesion.SetString("Rol", user.AccesLevel.ToString());
            return true;
        }
        public void Logout() => Sesion.Clear();
        public bool IsAuthenticated() => Sesion.GetString("Usuario") is not null;
        public bool HasAccesLevel(string rol) => Sesion.GetString("Rol") == rol;
    }
}
