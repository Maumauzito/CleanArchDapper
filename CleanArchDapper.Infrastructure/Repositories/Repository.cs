using CleanArchDapper.Domain.Interfaces;
using Dapper;
using System.Data;

namespace CleanArchDapper.Infrastructure.Repositories
{
    public class Repository<T> :IRepository<T> where T : class
    {
        private readonly IDbConnection _dbConnection;

        public Repository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<T>> GetAllAsync(string query)
        {
            return await _dbConnection.QueryAsync<T>(query);
        }

        public async Task<T> GetByIdAsync(string query, object parameters)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<T>(query, parameters);
        }

        public async Task<int> AddAsync(string query, object parameters)
        {
            return await _dbConnection.ExecuteAsync(query, parameters);
        }

        public async Task<int> UpdateAsync(string query, object parameters)
        {
            return await _dbConnection.ExecuteAsync(query, parameters);
        }

        public async Task<int> DeleteAsync(string query, object parameters)
        {
            return await _dbConnection.ExecuteAsync(query, parameters);
        }
    }
}
