public class AutenticacionService(
    IUsuarioRepository usuarios,
    IHttpContextAccessor httpContextAccessor,
    ILogger<AutenticacionService> logger) : IAutenticacionService
{
    public const string ClaveUsuario = "Usuario";
    public const string ClaveNombre = "Nombre";
    public const string ClaveRol = "Rol";

    private ISession Sesion => httpContextAccessor.HttpContext!.Session;

    public bool Login(string nombreUsuario, string clave)
    {
        Usuario? usuario = usuarios.Obtener(nombreUsuario);
        if (usuario is null || usuario.Clave != clave)
        {
            logger.LogWarning("Login fallido para el usuario {NombreUsuario}", nombreUsuario);
            return false;
        }

        Sesion.SetString(ClaveUsuario, usuario.NombreUsuario);
        Sesion.SetString(ClaveNombre, usuario.Nombre);
        Sesion.SetString(ClaveRol, usuario.Rol);

        logger.LogInformation("{NombreUsuario} inició sesión ({Rol})", usuario.NombreUsuario, usuario.Rol);
        return true;
    }

    public void Logout() => Sesion.Clear();

    public bool EstaAutenticado() => Sesion.GetString(ClaveUsuario) is not null;

    public bool TieneRol(string rol) => Sesion.GetString(ClaveRol) == rol;
}