using DapperRepo.Models;

namespace DapperRepo.Repository.Infra
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<int> CreateAsync(Product product);

        Task<int> UpdateAsync(Product product);

        Task<int> DeleteAsync(int id);
    }
}
