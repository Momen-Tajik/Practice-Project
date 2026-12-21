
using Clean_arch.Domain.UserAggregate;
using Clean_arch.Domain.Users;
using MediatR;

namespace Clean_arch.Application.Users.Register;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IPublisher _publisher;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IPublisher publisher)
    {
        _userRepository = userRepository;
        _publisher = publisher;
    }

    public async Task<Guid> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = User.RegisterUser(
            request.Email,
            request.PhoneNumber
        );

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        foreach (var domainEvent in user.DomainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }

        user.ClearDomainEvents();

        return user.Id;
    }
}
