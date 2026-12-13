using System.ComponentModel.DataAnnotations;

namespace Fisioterapia.Application.Dtos.DtoTerapeuta;

public class CreateTerapeutaDto
{
    [Required, StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Range(18, 120)]
    public int Edad { get; set; }

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Especialidad { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string NumeroLicencia { get; set; } = string.Empty;
}
