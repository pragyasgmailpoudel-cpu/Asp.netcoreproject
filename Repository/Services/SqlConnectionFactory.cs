using DapperRepo.Repository.Infra;
using Microsoft.Data.SqlClient;
using System.Data;
 
namespace DapperRepo.Repository.Services
{
    public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public IDbConnection CreateConnection() =>
            new SqlConnection(connectionString);
        
    }
}
