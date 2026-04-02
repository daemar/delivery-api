using Delivery.Application.Responses;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(string id);
        Task<List<T>> GetEntitiesAsync(
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null);
        Task<int> AddAsync(T entity);
        Task<T> AddAndReturnEntityAsync(T entity);
        Task<int> AddRangeAsync(ICollection<T> entity);
        Task<int> UpdateAsync(T entity);
        Task<int> DeleteAsync(string id);
        Task<int> ExecuteInTransactionAsync(Func<Task> action);
    }
}
