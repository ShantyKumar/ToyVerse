using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ToyVerse.Repository.Interfaces
{
    public interface IDataInfrastructure
    {
        Task<IEnumerable<T>> QueryAsync<T>(
            string storedProcedure,
            object? parameters = null
        );

        Task<T?> QueryFirstOrDefaultAsync<T>(
            string storedProcedure,
            object? parameters = null
        );

        Task<int> ExecuteAsync(
            string storedProcedure,
            object? parameters = null
        );

        Task<T> ExecuteScalarAsync<T>(
            string storedProcedure,
            object? parameters = null
        );

        Task<SqlMapper.GridReader> QueryMultipleAsync(
            string storedProcedure,
            object? parameters = null
        );
    }
}
