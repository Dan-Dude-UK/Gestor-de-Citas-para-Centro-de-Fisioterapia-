using Fisioterapia.Application.Dtos.DtoPago;

namespace Fisioterapia.Application.Interfaces.Service;

public interface IPagoServices : ICrudServices<ReadPagoDto, CreatePagoDto>
{
    Task<ReadSaldoDto> GetSaldo(int citaId);
}
