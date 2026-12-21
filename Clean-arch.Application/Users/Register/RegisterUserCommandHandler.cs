
using Clean_arch.Domain.UserAggregate;
using Clean_arch.Domain.Users;
using MediatR;

namespace Clean_arch.Application.Users.Register;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;

    public RegisterUserCommandHandler(
        IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        // Create User
        var user = User.RegisterUser(request.Email);

        // Save User
        await _userRepository.AddAsync(user);

        // Save Changes
        await _userRepository.SaveChangesAsync();

        return user.Id;
    }
}
