using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchDapper.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(string query);
        Task<T> GetByIdAsync(string query, object parameters);
        Task<int> AddAsync(string query, object parameters);
        Task<int> UpdateAsync(string query, object parameters);
        Task<int> DeleteAsync(string query, object parameters);
    }
}
