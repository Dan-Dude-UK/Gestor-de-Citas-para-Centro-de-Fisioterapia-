using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoTratamiento;

public class ReadTratamientoDto : IReadDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TerapeutaId { get; set; }
    public string Diagnostico { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;
    public int TotalSesiones { get; set; }
    public DateOnly FechaInicio { get; set; }
    public EstadoTratamiento Estado { get; set; }
}
