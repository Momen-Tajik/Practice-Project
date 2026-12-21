
using Clean_arch.Query.Shared.Repository;

namespace Clean_arch.Query.Models.Users;

public interface IUserQueryRepository : IBaseQueryRepository<UserQueryModel>
{
    Task<UserQueryModel?> GetByEmailAsync(string email);
}
