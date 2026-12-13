using System.Linq.Expressions;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Core;
using Fisioterapia.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Fisioterapia.Infrastructure.Repositories;

// Repositorio base: traduce entre las entidades del dominio y los modelos de la BD
public abstract class Repository<TEntity, TModel>(FisioterapiaDbContext db) : IRepository<TEntity>
    where TEntity : BaseEntity
    where TModel : BaseEntity, new()
{
    protected IQueryable<TModel> Set => db.Set<TModel>().AsNoTracking();

    protected abstract TEntity ToEntity(TModel model);
    protected abstract void CopyToModel(TEntity entity, TModel model);

    protected async Task<IEnumerable<TEntity>> Listar(Expression<Func<TModel, bool>> filtro)
    {
        var models = await Set.Where(filtro).OrderBy(m => m.Id).ToListAsync();
        return models.Select(ToEntity).ToList();
    }

    public Task<IEnumerable<TEntity>> GetAll() => Listar(_ => true);

    public async Task<TEntity?> GetById(int id)
    {
        var model = await Set.FirstOrDefaultAsync(m => m.Id == id);
        return model is null ? null : ToEntity(model);
    }

    public async Task<int> Add(TEntity entity)
    {
        var model = new TModel();
        CopyToModel(entity, model);
        db.Set<TModel>().Add(model);
        await db.SaveChangesAsync();
        return model.Id;
    }

    public async Task Update(TEntity entity)
    {
        var model = await db.Set<TModel>().FindAsync(entity.Id);
        if (model is null) return;
        CopyToModel(entity, model);
        await db.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var model = await db.Set<TModel>().FindAsync(id);
        if (model is null) return;
        db.Set<TModel>().Remove(model);
        await db.SaveChangesAsync();
    }
}
