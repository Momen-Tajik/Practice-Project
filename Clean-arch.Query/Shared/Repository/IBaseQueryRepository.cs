using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.Shared.Repository
{
    public interface IBaseQueryRepository<TEntity> where TEntity:BaseQueryModel
    {
        Task<TEntity?> GetByIdAsync(Guid id);

        Task<List<TEntity>> GetAllAsync();

        Task InsertAsync(TEntity entity);

        Task UpdateAsync(Guid id, TEntity entity);

        Task DeleteAsync(Guid id);
    }
}
