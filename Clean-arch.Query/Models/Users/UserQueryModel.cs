using Clean_arch.Query.Shared;

namespace Clean_arch.Query.Models.Users;

public class UserQueryModel : BaseQueryModel
{
    public string Email { get; set; }

    public string? Name { get; set; }

    public string? Family { get; set; }

    public string? PhoneNumber { get; set; }
}