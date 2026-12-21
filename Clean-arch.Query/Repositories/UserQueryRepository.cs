
using Clean_arch.Query.Models.Users;
using Clean_arch.Query.Shared.Repository;
using MongoDB.Driver;
namespace Clean_arch.Query.Repositories;

public class UserQueryRepository
    : BaseQueryRepository<UserQueryModel>, IUserQueryRepository
{
    private readonly IMongoCollection<UserQueryModel> _collection;

    public UserQueryRepository(IMongoClient client)
        : base(client)
    {
        var database = client.GetDatabase("Clean-Arch");

        _collection = database.GetCollection<UserQueryModel>(
            "Users"
        );
    }

    public async Task<UserQueryModel?> GetByEmailAsync(string email)
    {
        Console.WriteLine($"Requested Email: [{email}]");

        var allUsers = await _collection
            .Find(Builders<UserQueryModel>.Filter.Empty)
            .ToListAsync();

        Console.WriteLine($"Users Count: {allUsers.Count}");

        foreach (var user in allUsers)
        {
            Console.WriteLine($"Database Email: [{user.Email}]");
        }

        var result = await _collection
            .Find(x => x.Email == email)
            .FirstOrDefaultAsync();

        Console.WriteLine($"Found User: {result != null}");

        return result;
    }
}
