
namespace Clean_arch.Domain.Shared;

public sealed class Money : BaseValueObject
{
    private Money()
    {
        
    }
    public long RialValue { get; }

    public Money(long rialValue)
    {
        if (rialValue < 0)
            throw new ArgumentOutOfRangeException(
                nameof(rialValue),
                "Money cannot be negative.");

        RialValue = rialValue;
    }

    public static Money Zero => new Money(0);

    // Toman -> Rial
    public static Money FromToman(long value)
        => new Money(checked(value * 10));

    // Rial -> Rial
    public static Money FromRial(long value)
        => new Money(value);

    // Addition
    public static Money operator +(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.RialValue + b.RialValue));
    }

    // Subtraction
    public static Money operator -(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.RialValue - b.RialValue));
    }

    // Multiplication
    public static Money operator *(Money money, int count)
    {
        ArgumentNullException.ThrowIfNull(money);

        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        return new Money(checked(money.RialValue * count));
    }

    public long ToToman() => RialValue / 10;

    public long ToRial() => RialValue;

    public override string ToString()
        => $"{RialValue:N0} ریال";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return RialValue;
    }
}
