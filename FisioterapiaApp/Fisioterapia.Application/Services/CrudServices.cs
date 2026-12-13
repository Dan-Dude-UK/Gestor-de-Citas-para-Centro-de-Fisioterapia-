using Fisioterapia.Application.Exceptions;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Core;

namespace Fisioterapia.Application.Services;

// Flujo comun: cada servicio solo define como mapear y que reglas validar
public abstract class CrudServices<TEntity, TRead, TCreate>(IRepository<TEntity> repo)
    : ICrudServices<TRead, TCreate>
    where TEntity : BaseEntity, new()
    where TRead : IReadDto
{
    protected abstract TRead ToDto(TEntity entity);
    protected abstract void Aplicar(TCreate dto, TEntity entity);
    protected virtual Task Validar(TEntity entity) => Task.CompletedTask;
    protected virtual bool Visible(TEntity entity) => true;

    protected async Task<TEntity> Buscar(int id) =>
        await repo.GetById(id)
        ?? throw new NoEncontradoException($"No existe {typeof(TEntity).Name} con id {id}.");

    public async Task<IEnumerable<TRead>> GetAll() =>
        (await repo.GetAll()).Where(Visible).Select(ToDto).ToList();

    public async Task<TRead> GetById(int id) => ToDto(await Buscar(id));

    public async Task<TRead> Add(TCreate dto)
    {
        var entity = new TEntity();
        Aplicar(dto, entity);
        await Validar(entity);
        entity.Id = await repo.Add(entity);
        return ToDto(entity);
    }

    public virtual async Task Update(int id, TCreate dto)
    {
        var entity = await Buscar(id);
        Aplicar(dto, entity);
        await Validar(entity);
        await repo.Update(entity);
    }

    public virtual async Task Delete(int id)
    {
        await Buscar(id);
        await repo.Delete(id);
    }
}
