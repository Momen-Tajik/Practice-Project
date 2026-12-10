
namespace Clean_arch.Domain.Shared;

public sealed class Money : BaseValueObject
{
    public long RialValue { get; }

    public Money(long value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Money cannot be negative.");

        RialValue = value;
    }

    public static Money Zero => new Money(0);

    // Toman -> Rial
    public static Money FromToman(long value)
        => new Money(checked(value * 10));

    // Rial -> Rial
    public static Money FromRial(long value)
        => new Money(value);

    public static Money operator +(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.RialValue + b.RialValue));
    }

    public static Money operator -(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.RialValue - b.RialValue));
    }

    public static Money operator *(Money money, int multiplier)
    {
        ArgumentNullException.ThrowIfNull(money);

        return new Money(checked(money.RialValue * multiplier));
    }

    public static Money operator /(Money money, int divisor)
    {
        ArgumentNullException.ThrowIfNull(money);

        if (divisor == 0)
            throw new DivideByZeroException();

        return new Money(money.RialValue / divisor);
    }

    public static bool operator >(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return a.RialValue > b.RialValue;
    }

    public static bool operator <(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return a.RialValue < b.RialValue;
    }

    public static bool operator >=(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return a.RialValue >= b.RialValue;
    }

    public static bool operator <=(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return a.RialValue <= b.RialValue;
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
