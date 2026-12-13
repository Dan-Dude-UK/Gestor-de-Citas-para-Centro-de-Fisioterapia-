using Fisioterapia.Application.Dtos.DtoCita;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Application.Interfaces.Service;

public interface ICitaServices : ICrudServices<ReadCitaDto, CreateCitaDto>
{
    Task<IEnumerable<ReadCitaDto>> GetAgenda(int terapeutaId, DateOnly fecha);
    Task CambiarEstado(int id, EstadoCita estado);
}
