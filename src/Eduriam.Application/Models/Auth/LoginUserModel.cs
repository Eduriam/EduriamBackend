using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Auth;

public class LoginUserModel
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}
