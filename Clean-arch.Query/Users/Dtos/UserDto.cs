namespace Clean_arch.Query.Users.DTOs;

public class UserDto
{
    public Guid Id { get; set; }

    public string Email { get; set; }

    public string? Name { get; set; }

    public string? Family { get; set; }

    public string? PhoneNumber { get; set; }
}