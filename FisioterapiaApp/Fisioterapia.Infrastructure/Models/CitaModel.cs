using Fisioterapia.Domain.Core;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Infrastructure.Models;

public class CitaModel : BaseEntity
{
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
