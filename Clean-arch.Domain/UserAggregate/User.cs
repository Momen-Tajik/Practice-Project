
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.UserAggregate.Events;

namespace Clean_arch.Domain.Users;

public class User : AggregateRoot
{
    public Guid Id { get; private set; }

    public string Email { get; private set; }

    public string Name { get; private set; }

    public string Family { get; private set; }

    public PhoneNumber PhoneNumber { get; private set; }

    public User(
        string name,
        string family,
        PhoneNumber phoneNumber,
        string email) : base(DateTime.UtcNow)
    {
        Id = Guid.NewGuid();

        ChangeName(name, family);
        ChangePhoneNumber(phoneNumber);
        Email = email;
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

    public static User RegisterUser(string email)
    {
        var user = new User("", "", null, email);
        user.AddDomainEvent(new UserRegistered(user.Id, email));
        return user;
    }
}
