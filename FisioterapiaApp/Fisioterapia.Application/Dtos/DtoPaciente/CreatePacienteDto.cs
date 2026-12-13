using System.ComponentModel.DataAnnotations;

namespace Fisioterapia.Application.Dtos.DtoPaciente;

public class CreatePacienteDto
{
    [Required, StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Edad { get; set; }

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Antecedentes { get; set; } = string.Empty;
}
