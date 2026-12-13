using Fisioterapia.Domain.Core;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Domain.Entities;

// Pago (total o abono) de una cita
public class Pago : BaseEntity
{
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public MetodoPago Metodo { get; set; }
}
