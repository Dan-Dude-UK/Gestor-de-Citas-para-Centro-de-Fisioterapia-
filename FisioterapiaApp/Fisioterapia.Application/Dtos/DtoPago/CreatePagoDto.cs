using System.ComponentModel.DataAnnotations;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Application.Dtos.DtoPago;

public class CreatePagoDto
{
    [Range(1, int.MaxValue)]
    public int CitaId { get; set; }

    [Range(0.01, 1000000)]
    public decimal Monto { get; set; }

    [Required, EnumDataType(typeof(MetodoPago))]
    public MetodoPago? Metodo { get; set; }
}
