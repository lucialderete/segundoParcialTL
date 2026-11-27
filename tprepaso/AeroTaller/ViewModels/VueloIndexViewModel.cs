using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

public class VueloIndexViewModel
{
    [Display(Name = "Destino")]
    public int? DestinoId { get; set; }

    [Display(Name = "Desde")]
    [DataType(DataType.Date)]
    public DateTime? Desde { get; set; }

    [ValidateNever] public List<SelectListItem> Destinos { get; set; } = [];
    [ValidateNever] public List<VueloListadoViewModel> Resultados { get; set; } = [];
}