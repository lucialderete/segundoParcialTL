using System.ComponentModel.DataAnnotations;

namespace SistemaPresupuestos.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingrese su usuario.")]
    public string Usuario { get; set; } = "";

    [Required(ErrorMessage = "Ingrese su contraseña.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = "";
}