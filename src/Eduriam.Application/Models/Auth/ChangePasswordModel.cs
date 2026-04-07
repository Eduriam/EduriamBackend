namespace Eduriam.Application.Models.Auth;

public class ChangePasswordModel
{
    public string ResetToken { get; set; } = default!;
    public int UserId { get; set; }
    public string Password { get; set; } = default!;
}
