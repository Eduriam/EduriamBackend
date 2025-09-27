using System.Linq.Expressions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : EntityBase
{
    readonly protected AppDbContenxt _dbContext;

    public RepositoryBase(AppDbContenxt dataContext)
    {
        _dbContext = dataContext;
    }

    public void Add(TEntity entity)
        => _dbContext.Set<TEntity>().Add(entity);

    public void AddRange(IEnumerable<TEntity> entities)
        => _dbContext.Set<TEntity>().AddRange(entities);

    public async Task<IEnumerable<TEntity>> FindByConditionAsync(Expression<Func<TEntity, bool>> condition)
        => await _dbContext.Set<TEntity>().Where(condition).ToListAsync();

    public async Task<IEnumerable<TEntity>> GetAllAsync()
        => await _dbContext.Set<TEntity>().ToListAsync();

    public async Task<TEntity?> GetByIdAsync(int id)
        => await _dbContext.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == id);

    public void Remove(TEntity entity)
        => _dbContext.Set<TEntity>().Remove(entity);

    public void RemoveRange(IEnumerable<TEntity> entities)
        => _dbContext.Set<TEntity>().RemoveRange(entities);
}

