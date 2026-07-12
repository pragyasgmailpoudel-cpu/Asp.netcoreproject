using DapperRepo.Models;
using DapperRepo.Repository.Infra;
using System.Data;

namespace DapperRepo.Repository.Services
{
    public class ProductRepository(IDapperExecutor dapper) : IProductRepository
    {
        public async Task<int> CreateAsync(Product product)
        {
            return await dapper.ExecuteAsync("[dbo].[sp_Product_Insert]", new {  Name = product.Name, Price = product.Price, Quantity = product.Quantity },commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await dapper.ExecuteAsync("[dbo].[sp_Product_Delete]", new { Id = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync()
        {
            return await dapper.QueryAsync<Product>("[dbo].[sp_Prouduct_GetAll]", commandType: CommandType.StoredProcedure);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await dapper.QuerySingleAsync<Product>("[dbo].[sp_Product_GetById]", new {Id=id},
            commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAsync(Product product)
        {
            return await dapper.ExecuteAsync("[dbo].[sp_Product_Update]", new {Id = product.Id, Name = product.Name, Price=product.Price,Quantity = product.Quantity},commandType: CommandType.StoredProcedure);
        }
    }
}
