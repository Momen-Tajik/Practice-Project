
using FluentValidation;

namespace Clean_arch.Application.Users.Register;

public class RegisterUserCommandValidator
    : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("ایمیل را وارد کنید.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("فرمت ایمیل معتبر نیست.");
    }
}
