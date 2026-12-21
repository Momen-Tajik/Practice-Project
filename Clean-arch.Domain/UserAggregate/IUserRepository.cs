
using Clean_arch.Domain.Users;

namespace Clean_arch.Domain.UserAggregate;

public interface IUserRepository
{
    Task AddAsync(User user);

    Task UpdateAsync(User user);

    Task DeleteAsync(User user);


    Task<User?> GetByIdAsync(Guid userId);


    Task SaveChangesAsync();
}
