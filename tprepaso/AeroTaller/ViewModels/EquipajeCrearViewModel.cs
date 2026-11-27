using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

public class EquipajeCrearViewModel
{
    public int ReservaId { get; set; }

    [Display(Name = "Tipo de equipaje")]
    [Required(ErrorMessage = "El tipo de equipaje es obligatorio.")]
    public TipoEquipaje? Tipo { get; set; }

    [Display(Name = "Peso (kg)")]
    [Required(ErrorMessage = "El peso es obligatorio.")]
    [Range(0.1, 100, ErrorMessage = "El peso debe estar entre {1} y {2} kg.")]
    public decimal? PesoKg { get; set; }

    [ValidateNever] public string Vuelo { get; set; } = "";
    [ValidateNever] public string Pasajero { get; set; } = "";
    [ValidateNever] public string Asiento { get; set; } = "";
}