using System.Linq.Expressions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : EntityBase
{
    readonly protected AppDbContenxt _dataContext;

    public RepositoryBase(AppDbContenxt dataContext)
    {
        _dataContext = dataContext;
    }

    public void Add(TEntity entity)
        => _dataContext.Set<TEntity>().Add(entity);

    public void AddRange(IEnumerable<TEntity> entities)
        => _dataContext.Set<TEntity>().AddRange(entities);

    public async Task<IEnumerable<TEntity>> FindByCondition(Expression<Func<TEntity, bool>> condition)
        => await _dataContext.Set<TEntity>().Where(condition).ToListAsync();

    public async Task<IEnumerable<TEntity>> GetAll()
        => await _dataContext.Set<TEntity>().ToListAsync();

    public async Task<TEntity?> GetById(int id)
        => await _dataContext.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == id);

    public void Remove(TEntity entity)
        => _dataContext.Set<TEntity>().Remove(entity);

    public void RemoveRange(IEnumerable<TEntity> entities)
        => _dataContext.Set<TEntity>().RemoveRange(entities);
}

