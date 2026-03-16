using bt6.Models;
using Microsoft.EntityFrameworkCore;
namespace bt6.Repository
{
    public interface IProductRepository
    {

        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product> GetByIdAsync(int id);

        Task AddAsync(Product product);

        Task UpdateAsync(Product product);

        Task DeleteAsync(int id);
    }
}
