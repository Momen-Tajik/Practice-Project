
namespace Clean_arch.Domain.Shared;

public sealed class Money : BaseValueObject
{
    public long Value { get; }

    private Money(long value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value));

        Value = value;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static Money Zero => new Money(0);

    public static Money FromToman(long value)
        => new Money(value);

    public static Money FromRial(long value)
        => new Money(checked(value * 10));

    public static Money operator +(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.Value + b.Value));
    }

    public static Money operator -(Money a, Money b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        return new Money(checked(a.Value - b.Value));
    }

    public static Money operator *(Money money, int multiplier)
    {
        ArgumentNullException.ThrowIfNull(money);

        return new Money(checked(money.Value * multiplier));
    }

    public static Money operator /(Money money, int divisor)
    {
        ArgumentNullException.ThrowIfNull(money);

        if (divisor == 0)
            throw new DivideByZeroException();

        return new Money(money.Value / divisor);
    }

    public static bool operator >(Money a, Money b)
        => a.Value > b.Value;

    public static bool operator <(Money a, Money b)
        => a.Value < b.Value;

    public static bool operator >=(Money a, Money b)
        => a.Value >= b.Value;

    public static bool operator <=(Money a, Money b)
        => a.Value <= b.Value;

    public long ToToman() => Value;

    public long ToRial() => Value / 10;

    public override string ToString()
        => $"{Value:N0} تومان";
}
