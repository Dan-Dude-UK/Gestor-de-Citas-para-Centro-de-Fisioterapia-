using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Interfaces.Repository;

public interface IPagoRepository : IRepository<Pago>
{
    Task<IEnumerable<Pago>> GetByCita(int citaId);
}
