using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoHorario;

public class ReadHorarioDto : IReadDto
{
    public int Id { get; set; }
    public int TerapeutaId { get; set; }
    public DiaSemana Dia { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
}
