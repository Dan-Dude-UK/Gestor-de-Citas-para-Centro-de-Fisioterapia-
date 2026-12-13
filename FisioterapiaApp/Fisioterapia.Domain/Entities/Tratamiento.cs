using Fisioterapia.Domain.Core;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Domain.Entities;

// Plan de varias sesiones para un paciente
public class Tratamiento : BaseEntity
{
    public int PacienteId { get; set; }
    public int TerapeutaId { get; set; }
    public string Diagnostico { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;
    public int TotalSesiones { get; set; }
    public DateOnly FechaInicio { get; set; }
    public EstadoTratamiento Estado { get; set; }
}
