using Fisioterapia.Domain.Core;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Domain.Entities;

// Bloque semanal en que atiende un terapeuta
public class Horario : BaseEntity
{
    public int TerapeutaId { get; set; }
    public DiaSemana Dia { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
}
