using System.Data;

namespace DapperRepo.Repository.Infra
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
