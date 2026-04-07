namespace Eduriam.Application.Models.Users;

public class ChangeEmailConfirmModel
{
    public string Token { get; set; } = default!;
    public int UserId { get; set; }
    public string NewEmail { get; set; } = default!;
}
