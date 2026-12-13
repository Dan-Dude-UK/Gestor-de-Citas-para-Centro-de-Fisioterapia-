using System.ComponentModel.DataAnnotations;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Application.Dtos.DtoHorario;

public class CreateHorarioDto
{
    [Range(1, int.MaxValue)]
    public int TerapeutaId { get; set; }

    [Required, EnumDataType(typeof(DiaSemana))]
    public DiaSemana? Dia { get; set; }

    [Required]
    public TimeOnly? HoraInicio { get; set; }

    [Required]
    public TimeOnly? HoraFin { get; set; }
}
