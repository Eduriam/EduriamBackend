using Eduriam.Data.Entities;
using System.Linq.Expressions;

namespace Eduriam.Data.Repositories.Contracts;

public interface IRepositoryBase<TEntity> where TEntity : EntityBase
{
    Task<TEntity?> GetByIdAsync(int id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<IEnumerable<TEntity>> FindByConditionAsync(Expression<Func<TEntity, bool>> condition);
    void Add(TEntity entity);
    void AddRange(IEnumerable<TEntity> entities);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}
