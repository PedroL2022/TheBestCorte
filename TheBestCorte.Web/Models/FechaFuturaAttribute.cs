using System.ComponentModel.DataAnnotations;

namespace TheBestCorte.Web.Models;

public class FechaFuturaAttribute : ValidationAttribute
{
    public FechaFuturaAttribute() : base("La fecha y hora deben ser futuras") { }

    public override bool IsValid(object value) => value is not DateTime fecha || fecha > DateTime.Now;
}
