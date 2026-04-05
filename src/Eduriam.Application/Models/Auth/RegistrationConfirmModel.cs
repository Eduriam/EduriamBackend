namespace Eduriam.Application.Models.Auth;

public class RegistrationConfirmModel
{
    public int UserId { get; set; }
    public string ConfirmationToken { get; set; } = default!;
}
