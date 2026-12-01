using System.ComponentModel.DataAnnotations;

namespace TheBestCorte.Web.Models;

public class Cita
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del cliente es obligatorio")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
    public string Cliente { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "Selecciona un servicio")]
    public string Servicio { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias")]
    [FechaFutura]
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha y hora")]
    public DateTime? FechaHora { get; set; }

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    public string Notas { get; set; }
}
