using DapperRepo.Models;
using DapperRepo.Repository.Infra;
using System.Data;

namespace DapperRepo.Repository.Services
{
    public class AuthRepository(IDapperExecutor dapper) : IAuthRepository

    {
        public async Task<IReadOnlyList<Login>> LoginAsync()
        {
            return await dapper.QueryAsync<Login>("[dbo].[spGetAllLogins]", commandType: CommandType.StoredProcedure);
        }

        public async Task<Login?> GetLoginById(int id)
        {
            return await dapper.QuerySingleAsync<Login>("[dbo].[spGetLoginById]", new { Id = id },
            commandType: CommandType.StoredProcedure);
        }

        public async Task<Login?> GetLoginByUsername(string username)
        {
            return await dapper.QuerySingleAsync<Login>("[dbo].[spLogin_getByUsername]", new { Username = username },
                commandType: CommandType.StoredProcedure);
        }
    }
}
