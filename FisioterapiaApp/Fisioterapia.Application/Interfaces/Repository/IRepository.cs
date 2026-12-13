using Fisioterapia.Domain.Core;

namespace Fisioterapia.Application.Interfaces.Repository;

// Operaciones CRUD comunes a todas las entidades
public interface IRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAll();
    Task<T?> GetById(int id);
    Task<int> Add(T entity);
    Task Update(T entity);
    Task Delete(int id);
}
