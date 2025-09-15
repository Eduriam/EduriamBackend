using System.Linq.Expressions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories
{
    public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : EntityBase
    {
        protected readonly DataContext dataContext;
        public RepositoryBase(DataContext _dataContext)
        {
            dataContext = _dataContext;
        }

        public void Add(TEntity entity)
        {
            dataContext.Set<TEntity>().Add(entity);
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            dataContext.Set<TEntity>().AddRange(entities);

        }

        public async Task<IEnumerable<TEntity>> FindByCondition(Expression<Func<TEntity, bool>> condition)
        {
            return await dataContext.Set<TEntity>().Where(condition).ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAll()
        {
            return await dataContext.Set<TEntity>().ToListAsync();

        }

        public async Task<TEntity> GetById(long id)
        {
            return await dataContext.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == id);
        }

        public void Remove(TEntity entity)
        {
            dataContext.Set<TEntity>().Remove(entity);
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            dataContext.Set<TEntity>().RemoveRange(entities);

        }
    }
}

