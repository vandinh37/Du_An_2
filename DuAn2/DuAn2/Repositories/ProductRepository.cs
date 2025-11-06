using DuAn2.Data;
using DuAn2.Models;
using DuAn2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuAn2.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await _db.Products.AsNoTracking().ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _db.Products.FindAsync(id);

        public async Task AddAsync(Product product) =>
            await _db.Products.AddAsync(product);

        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Product product)
        {
            _db.Products.Remove(product);
            await Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync() =>
            await _db.SaveChangesAsync() > 0;
    }
}
