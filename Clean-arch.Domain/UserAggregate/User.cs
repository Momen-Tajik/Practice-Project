
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.UserAggregate.Events;

namespace Clean_arch.Domain.Users;

public class User : AggregateRoot
{
    public Guid Id { get; private set; }

    public string Email { get; private set; }

    public string? Name { get; private set; }

    public string? Family { get; private set; }

    public PhoneNumber? PhoneNumber { get; private set; }

    private User(string email)
        : base(DateTime.UtcNow)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        Id = Guid.NewGuid();
        Email = email.Trim();
    }


    public static User RegisterUser(
        string email,
        string phoneNumber)
    {
        var user = new User(email);

        user.ChangePhoneNumber(
            PhoneNumber.Create(phoneNumber)
        );

        user.AddDomainEvent(
            new UserRegistered(user.Id, user.Email)
        );


        return user;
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

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        Email = email.Trim();
    }
}
