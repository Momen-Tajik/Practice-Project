
using MediatR;

namespace Clean_arch.Application.Users.Register;

public class RegisterUserCommand : IRequest<Guid>
{
    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public RegisterUserCommand(
        string email,
        string phoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
    }
}
