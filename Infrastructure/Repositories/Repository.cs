using System.Linq.Expressions;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // SELECT * FROM Products WHERE Id = @id
        public async Task<T?> GetByIdAsync(Guid id)
        {
            //var entity = await _dbSet.FindAsync(id); hace dos cosas: 1 Consultó la base de datos: SELECT * FROM Products WHERE Id = @id
            // 2 - Registró la entidad en el Change Tracker: Product Id consultado, Estado = Unchanged, el valor en memoria = al valor en sql server, no hay diferencias
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                Console.WriteLine("codígo aqui debajo:");
                Console.WriteLine(_context.Entry(entity).State);
            }

            return entity;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        => _dbSet.Update(entity);

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
