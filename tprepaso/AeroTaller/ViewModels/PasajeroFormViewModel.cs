using System.ComponentModel.DataAnnotations;

public class PasajeroFormViewModel
{
    public int? Id { get; set; }
    public bool EsNuevo => Id is null;

    [Display(Name = "Nombre y apellido")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre tiene que tener entre {2} y {1} caracteres.")]
    public string Nombre { get; set; } = "";

    [Display(Name = "DNI")]
    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [RegularExpression(@"^\d{7,8}$", ErrorMessage = "El DNI son 7 u 8 números, sin puntos.")]
    public string Dni { get; set; } = "";

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Ese email no es válido.")]
    public string? Email { get; set; }

    public PasajeroFormViewModel() { }

    public PasajeroFormViewModel(Pasajero pasajero)
    {
        Id = pasajero.Id;
        Nombre = pasajero.Nombre;
        Dni = pasajero.Dni;
        Email = pasajero.Email;
    }

    public Pasajero APasajero() => new()
    {
        Id = Id ?? 0,
        Nombre = Nombre.Trim(),
        Dni = Dni,
        Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim()
    };
}