
using Clean_arch.Domain.Shared;

namespace Clean_arch.Domain.Users;

public class User
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Family { get; private set; }

    public PhoneNumber PhoneNumber { get; private set; }

    public User(
        string name,
        string family,
        PhoneNumber phoneNumber)
    {
        Id = Guid.NewGuid();

        ChangeName(name, family);
        ChangePhoneNumber(phoneNumber);
    }

    public void ChangeName(string name, string family)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(family))
            throw new ArgumentException("Family is required.");

        Name = name.Trim();
        Family = family.Trim();
    }

    public void ChangePhoneNumber(PhoneNumber phoneNumber)
    {
        ArgumentNullException.ThrowIfNull(phoneNumber);

        PhoneNumber = phoneNumber;
    }
}
