using System.ComponentModel.DataAnnotations;

namespace Fisioterapia.Application.Dtos.DtoTratamiento;

public class CreateTratamientoDto
{
    [Range(1, int.MaxValue)]
    public int PacienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int TerapeutaId { get; set; }

    [Required, StringLength(500)]
    public string Diagnostico { get; set; } = string.Empty;

    [StringLength(500)]
    public string Objetivo { get; set; } = string.Empty;

    [Range(1, 100)]
    public int TotalSesiones { get; set; }

    [Required]
    public DateOnly? FechaInicio { get; set; }
}
