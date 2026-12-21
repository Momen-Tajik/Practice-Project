
using Clean_arch.Domain.UserAggregate;
using Clean_arch.Domain.UserAggregate.Events;
using Clean_arch.Query.Models.Users;
using MediatR;

namespace Clean_arch.Query.EventHandlers.User;

public class UserRegisteredEventHandler
    : INotificationHandler<UserRegistered>
{
    private readonly IUserQueryRepository _readUserRepository;
    private readonly IUserRepository _writeUserRepository;

    public UserRegisteredEventHandler(
        IUserQueryRepository readUserRepository,
        IUserRepository writeUserRepository)
    {
        _readUserRepository = readUserRepository;
        _writeUserRepository = writeUserRepository;
    }

    public async Task Handle(
        UserRegistered notification,
        CancellationToken cancellationToken)
    {
        var user = await _writeUserRepository
            .GetByIdAsync(notification.UserId);

        if (user == null)
            return;

        await _readUserRepository.InsertAsync(
            new UserQueryModel
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber.Value
            }
        );
    }
}
