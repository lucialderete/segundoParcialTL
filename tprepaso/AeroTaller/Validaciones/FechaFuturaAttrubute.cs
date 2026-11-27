using System.ComponentModel.DataAnnotations;
using System.Data;

public class FechaFuturaAttribute : ValidationAttribute
{
    public FechaFuturaAttribute() : base("{0}: tiene que ser posterior a este momento"){}

    public override bool IsValid(object? value)
    {
        return value is not DateTime fecha || fecha > DateTime.Now;
    }
}