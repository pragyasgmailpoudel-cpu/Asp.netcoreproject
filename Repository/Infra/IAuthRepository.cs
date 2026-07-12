using DapperRepo.Models;

namespace DapperRepo.Repository.Infra
{
    public interface IAuthRepository
    {
        Task<IReadOnlyList<Login>> LoginAsync();

        Task<Login?> GetLoginById(int id);

        Task<Login?> GetLoginByUsername(string username);
    }
}
