
using MongoDB.Driver;

namespace Clean_arch.Query.Shared.Repository
{
    public class BaseQueryRepository<TEntity> : IBaseQueryRepository<TEntity> where TEntity : BaseQueryModel
    {
        private readonly IMongoCollection<TEntity> _collection;

        public BaseQueryRepository(IMongoClient client)
        {
            var database = client.GetDatabase("Clean-Arch");
            _collection = database.GetCollection<TEntity>(typeof(TEntity).Name);
        }

        public async Task<TEntity?> GetByIdAsync(Guid id)
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task InsertAsync(TEntity entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(Guid id, TEntity entity)
        {
            await _collection.ReplaceOneAsync(x => x.Id == id,entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _collection.DeleteOneAsync(x => x.Id == id);
        }
    }
}
