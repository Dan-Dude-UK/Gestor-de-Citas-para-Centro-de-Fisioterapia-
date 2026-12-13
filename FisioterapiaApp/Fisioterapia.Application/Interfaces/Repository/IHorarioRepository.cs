using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Interfaces.Repository;

public interface IHorarioRepository : IRepository<Horario>
{
    Task<IEnumerable<Horario>> GetByTerapeuta(int terapeutaId);
}
