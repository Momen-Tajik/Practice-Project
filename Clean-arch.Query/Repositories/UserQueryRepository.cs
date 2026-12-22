
using Clean_arch.Query.Models.Users;
using Clean_arch.Query.Shared.Repository;
using MongoDB.Driver;
namespace Clean_arch.Query.Repositories;

public class UserQueryRepository
    : BaseQueryRepository<UserQueryModel>, IUserQueryRepository
{
    private readonly IMongoCollection<UserQueryModel> _collection;

    public UserQueryRepository(IMongoClient client) : base(client)
    {
        var database = client.GetDatabase("Clean-Arch");

        _collection = database.GetCollection<UserQueryModel>("UserQueryModel");
    }

    public async Task<UserQueryModel?> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var normalizedEmail = email.Trim().ToLowerInvariant();

        var filter = Builders<UserQueryModel>.Filter.Eq(
            x => x.Email,
            normalizedEmail
        );

        return await _collection
            .Find(filter)
            .FirstOrDefaultAsync();
    }
}
