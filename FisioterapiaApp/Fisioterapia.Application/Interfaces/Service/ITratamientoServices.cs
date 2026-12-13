using Fisioterapia.Application.Dtos.DtoTratamiento;
using Fisioterapia.Domain.Enums;

namespace Fisioterapia.Application.Interfaces.Service;

public interface ITratamientoServices : ICrudServices<ReadTratamientoDto, CreateTratamientoDto>
{
    Task CambiarEstado(int id, EstadoTratamiento estado);
}
