using System.Data;

namespace DapperRepo.Repository.Infra
{
    public interface IDapperExecutor
    {
        Task<T?> QuerySingleAsync<T>(string sqlOrSp, object? param = null, CommandType commandType = CommandType.Text);

        Task<IReadOnlyList<T?>> QueryAsync<T>(string sqlOrSp,
                                              object? param = null,
                                              CommandType commandType = CommandType.Text);
        
        Task<int> ExecuteAsync(string sqlOrSp,
                                object? param = null,
                                CommandType commandType = CommandType.Text);

        Task<T> ExcecuteScalerAsync<T>(string sqlOrSp,
                                        object? param = null,
                                        CommandType commandType = CommandType.Text);



    }
}
