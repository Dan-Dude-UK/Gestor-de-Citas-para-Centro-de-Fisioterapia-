using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoCita;

public class ReadCitaDto : IReadDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int TerapeutaId { get; set; }
    public int TerapiaId { get; set; }
    public int? TratamientoId { get; set; }
    public DateTime FechaHora { get; set; }
    public int DuracionMinutos { get; set; }
    public decimal Costo { get; set; }
    public EstadoCita Estado { get; set; }
    public string Notas { get; set; } = string.Empty;
}
