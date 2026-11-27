using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ReservaCrearViewModel
{
    [Display(Name = "Vuelo")]
    [Required(ErrorMessage = "El vuelo es obligatorio")]
    public int? VueloId { get; set; }

    [Display(Name = "Pasajero")]
    [Required(ErrorMessage = "el pasajero es obligatorio")]
    public int? PasajeroId { get; set; }

    [Display(Name = "Asiento")]
    [Required(ErrorMessage = "el asiento es obligatorio")]
    [RegularExpression(@"^\s*\d{1,2}[A-Fa-f]\s*$", ErrorMessage = "el asiento es la fila y una letra de la A a la F")]
    public string Asiento { get; set; } = "";

    [ValidateNever] public List<SelectListItem> Vuelos { get; set; } = [];
    [ValidateNever] public List<SelectListItem> Pasajeros { get; set; } = [];
}