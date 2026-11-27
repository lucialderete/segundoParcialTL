public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Clave { get; set; } = "";
    public string Rol { get; set; } = "";
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Mostrador = "Mostrador";
}