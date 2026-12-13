namespace Fisioterapia.Application.Dtos.DtoPago;

public class ReadSaldoDto
{
    public int CitaId { get; set; }
    public decimal Costo { get; set; }
    public decimal Pagado { get; set; }
    public decimal Pendiente { get; set; }
}
