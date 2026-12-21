
using Clean_arch.Domain.Users;
using Clean_arch.Query.Users.DTOs;

namespace Clean_arch.Query.Users;

public class UserMapper
{
    public static UserDto? MapUserToDto(User? user)
    {
        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Family = user.Family,
            PhoneNumber = user.PhoneNumber?.Value
        };
    }
}
