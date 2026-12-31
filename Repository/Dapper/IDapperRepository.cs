using Dapper;

namespace ERP.Repository.Dapper
{
    public interface IDapperRepository
    {
        // 1. Multiple rows -> array / list
        Task<IEnumerable<T>> GetTaskAsync<T>(string storedProcedure, DynamicParameters? parameters = null);

        // 2. Single value (1, 0, string, null, anything) -> scalar
        Task<T?> GetScalarAsync<T>(string storedProcedure, DynamicParameters? parameters = null);

        // 3. Single row -> one object (null if no row)
        Task<T?> GetSingleAsync<T>(string storedProcedure, DynamicParameters? parameters = null);
    }
}