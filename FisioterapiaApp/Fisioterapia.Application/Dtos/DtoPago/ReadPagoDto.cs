using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoPago;

public class ReadPagoDto : IReadDto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public MetodoPago Metodo { get; set; }
}
