using System.Collections.Generic;
using System.Linq.Expressions;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<int> InsertAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> DeleteAsync(int id);
        //Task<IEnumerable<T>> GetAllAsync();
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetByConditionAsync(Expression<Func<T, bool>> filter);
        //Task<T?> GetByIdAsync(int id);       
        Task<IEnumerable<T>> GetAllAsync();       
        Task<T?> GetByIdAsync(int id);

        Task<T> GetByNameAsync(string name);
        Task<T> AddAsync(T entity);
        Task<int> SaveChangesAsync();
        int GetLastedRecordNumber();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        Task<T> FindAllModelAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        Task<List<T>> GetAllModelAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        Task AddRangeAsync(IEnumerable<T> entities);

        Task RemoveAsync(T entity);
        Task RemoveRangeAsync(List<T> entities);

    }
}

