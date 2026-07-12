using DapperRepo.Repository.Infra;
using System.Data;
using Dapper;

namespace DapperRepo.Repository.Services
{
    public class DapperExecutor(IDbConnectionFactory factory) : IDapperExecutor // as a parameter class ma send garne IDbConnectionFactory
    {
        public async Task<T> ExcecuteScalerAsync<T>(string sqlOrSp, object? param, CommandType commandType = CommandType.Text)
        {
            using var con = factory.CreateConnection();
            return await con.ExecuteScalarAsync<T>(sqlOrSp, param, commandType: commandType);
        }

        public async Task<int> ExecuteAsync(string sqlOrSp, object? param , CommandType commandType = CommandType.Text)
        {
            using var con = factory.CreateConnection();
            return await con.ExecuteAsync(sqlOrSp, param, commandType: commandType);
        }

        public async Task<IReadOnlyList<T?>>QueryAsync<T>(string sqlOrSp, object? param = null, CommandType commandType = CommandType.Text) 
        {
            using var con = factory.CreateConnection();
            var result = await con.QueryAsync<T>(sqlOrSp, param, commandType: commandType);
            return result.AsList();
        }

        public async Task<T?> QuerySingleAsync<T>(string sqlOrSp, object? param, CommandType commandType = CommandType.Text)  
        {
            using var con = factory.CreateConnection();
            return await con.QueryFirstOrDefaultAsync<T>(sqlOrSp, param, commandType: commandType);
             
        }
    }
}
