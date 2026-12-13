using System.ComponentModel.DataAnnotations;

namespace Fisioterapia.Application.Dtos.DtoCita;

public class CreateCitaDto
{
    [Range(1, int.MaxValue)]
    public int PacienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int TerapeutaId { get; set; }

    [Range(1, int.MaxValue)]
    public int TerapiaId { get; set; }

    public int? TratamientoId { get; set; }

    [Required]
    public DateTime? FechaHora { get; set; }

    [StringLength(1000)]
    public string Notas { get; set; } = string.Empty;
}
