using Delivery.Application.Interfaces.Repositories;
using Delivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task<T> GetByIdAsync(string id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task<List<T>> GetEntitiesAsync(
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null)
        {
            IQueryable<T> query = _context.Set<T>();

            // Aplicar el filtro si se proporciona
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Incluir relaciones si se proporciona
            if (include != null)
            {
                query = include(query);
            }

            // Ejecutar la consulta y devolver los resultados
            return await query.ToListAsync();
        }
        public async Task<int> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity); 
            return await _context.SaveChangesAsync();
        }
        public async Task<T> AddAndReturnEntityAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public async Task<int> AddRangeAsync(ICollection<T> entity) 
        { 
            _dbSet.AddRange(entity); 
            return await _context.SaveChangesAsync(); 
        }
        public async Task<int> UpdateAsync(T entity)
        {
             _dbSet.Update(entity);
            return await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(string id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                return await _context.SaveChangesAsync();
            }
            else 
            {
                return 0;
            }
        }
        public async Task<int> ExecuteInTransactionAsync(Func<Task> action)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await action(); // Ejecuta la acción proporcionada (en tu caso, el procesamiento de la compra)
                await transaction.CommitAsync();
                return 1; // Retorna 1 si todo fue exitoso
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error en la transacción: {ex.Message}");
                return 0; // Retorna 0 si hubo algún error
            }
        }
    }
}
