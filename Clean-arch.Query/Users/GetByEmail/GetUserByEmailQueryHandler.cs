using Clean_arch.Query.Models.Users;
using MediatR;

namespace Clean_arch.Query.Users.GetByEmail;

public class GetUserByEmailQueryHandler
    : IRequestHandler<GetUserByEmailQuery, UserQueryModel?>
{
    private readonly IUserQueryRepository _readRepository;

    public GetUserByEmailQueryHandler(
        IUserQueryRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<UserQueryModel?> Handle(
        GetUserByEmailQuery request,
        CancellationToken cancellationToken)
    {
        return await _readRepository.GetByEmailAsync(
            request.email
        );
    }
}