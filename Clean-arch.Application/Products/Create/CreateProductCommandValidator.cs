using Clean_arch.Application.Products.Create;
using FluentValidation;

public class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .WithMessage("نام محصول را وارد کنید.")
            .MinimumLength(3)
            .WithMessage("نام محصول باید حداقل ۳ کاراکتر باشد.");

        RuleFor(r => r.Description)
            .NotEmpty()
            .WithMessage("توضیحات را وارد کنید.")
            .MinimumLength(10)
            .WithMessage("توضیحات باید حداقل ۱۰ کاراکتر باشد.");

        RuleFor(r => r.Price)
            .NotNull()
            .WithMessage("قیمت محصول الزامی است.");
    }
}