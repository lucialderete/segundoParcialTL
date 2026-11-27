using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;


public class VueloCrearViewModel
{
    [Display(Name = "numero de vuelo")]
    [Required(ErrorMessage ="el numero es obligatorio")]
    [RegularExpression(@"^[Aa][Tt]\d{4}$", ErrorMessage = "El numero es AT seguido de 4 digitos")]
    public string Numero {get;set;} ="";

    [Display(Name ="origen")]
    [Required(ErrorMessage = "el origen es obligatorio")]
    public int ? OrigenId{get; set;} 


    [Display(Name = "Destino")]
    [Required(ErrorMessage ="el destino es obligatorio")]
    public int? DestinoId {get;set;}

    [Display(Name = "saldia")]
    [Required(ErrorMessage ="la fecha de salida es oblgatoria")]
    [FechaFutura]
    public DateTime? Salida{get;set;} = DateTime.Today.AddDays(7).AddHours(8);

    [Display(Name ="duracion(minutos)")]
    [Required(ErrorMessage ="la duracion es obligatoria")]
    [Range(20, 1200, ErrorMessage ="la duracion va de {1} a {2} minutos ")]
    public int? DuracionMinutos{get;set;}

    [Display(Name = "filas de asientos")]
    [Required(ErrorMessage = "la cantidad de filas es obligatoria")]
    [Range(1, 40, ErrorMessage = "el avion tiene entre {1}y {2} filas")]
    public int? Filas{get;set;}

    [Display(Name = "PreciO")]
    [Required(ErrorMessage ="El precio es obligatorio")]
    [Range(1000, 5000000, ErrorMessage ="el precio va de {1} a {2}")]
    public decimal? Precio{get;set;}

    [ValidateNever] public List<SelectListItem> Aeropuertos{get;set;} = [];
}