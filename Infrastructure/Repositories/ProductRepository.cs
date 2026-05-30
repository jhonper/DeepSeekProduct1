using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
            => await _dbSet.Where(p => p.Category == category && p.IsActive).ToListAsync();

        public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold)
            => await _dbSet.Where(p => p.Stock <= threshold && p.IsActive).ToListAsync();
    }
}
