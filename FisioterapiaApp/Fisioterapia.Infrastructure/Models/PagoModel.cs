using Fisioterapia.Domain.Core;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Infrastructure.Models;

public class PagoModel : BaseEntity
{
    public int CitaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public MetodoPago Metodo { get; set; }
}
