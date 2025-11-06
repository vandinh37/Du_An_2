using System.Collections.Generic;
using System.Threading.Tasks;
using DuAn2.Models;

namespace DuAn2.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<bool> SaveChangesAsync();
    }
}

