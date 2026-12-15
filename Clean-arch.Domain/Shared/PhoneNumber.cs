
using Clean_arch.Domain.Shared;
using System.Text.RegularExpressions;

namespace Clean_arch.Domain.Users;

public sealed class PhoneNumber : BaseValueObject
{
    public PhoneNumber()
    {
        
    }
    public string Value { get; }

    public PhoneNumber(string value)
    {
        Value = value;
    }

    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number is required.");

        var normalizedValue = value.Trim()
            .Replace(" ", "")
            .Replace("-", "");

        if (!Regex.IsMatch(normalizedValue, @"^09\d{9}$"))
            throw new ArgumentException("Invalid phone number.");

        return new PhoneNumber(normalizedValue);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
