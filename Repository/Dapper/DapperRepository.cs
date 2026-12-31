using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ERP.Repository.Dapper
{
    public class DapperRepository : IDapperRepository
    {
        private readonly string _connectionString;

        public DapperRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionString")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        // 1. Multiple rows -> list
        public async Task<IEnumerable<T>> GetTaskAsync<T>(string storedProcedure, DynamicParameters? parameters = null)
        {
            using var db = CreateConnection();
            return await db.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }

        // 2. Single value -> scalar
        public async Task<T?> GetScalarAsync<T>(string storedProcedure, DynamicParameters? parameters = null)
        {
            using var db = CreateConnection();
            return await db.ExecuteScalarAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }

        // 3. Single row -> one object
        public async Task<T?> GetSingleAsync<T>(string storedProcedure, DynamicParameters? parameters = null)
        {
            using var db = CreateConnection();
            return await db.QueryFirstOrDefaultAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}