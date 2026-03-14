using System.Linq.Expressions;

namespace DataAccess.Repository
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<TEntity> Add(TEntity entity);
        Task<bool> Update(TEntity entity);
        Task<bool> UpdateRetryHandle(TEntity entity);
        Task<bool> Delete(TEntity entity);
        Task<IEnumerable<TEntity>> GetMany(Expression<Func<TEntity, bool>>? expression = null, params string[] includeProperties);
        Task<TEntity> GetFirst(Expression<Func<TEntity, bool>>? expression = null, params string[] includeProperties);
        Task<bool> UpdateRange(IEnumerable<TEntity> entities);
        Task<bool> AddRange(IEnumerable<TEntity> entities);
        Task<bool> DeleteRange(IEnumerable<TEntity> entities);
    }
}
