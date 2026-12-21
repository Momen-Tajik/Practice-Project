
using FluentValidation;

namespace Clean_arch.Application.Users.Register;

public class RegisterUserCommandValidator
    : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("ایمیل را وارد کنید.")
            .EmailAddress()
            .WithMessage("فرمت ایمیل معتبر نیست.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("شماره تماس را وارد کنید.")
            .Matches(@"^09[0-9]{9}$")
            .WithMessage("شماره تماس معتبر نیست.");
    }
}
