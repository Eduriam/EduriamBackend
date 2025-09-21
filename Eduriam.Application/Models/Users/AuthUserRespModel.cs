namespace Eduriam.Application.Models.Users;

public class AuthUserRespModel
{
    public string? IdToken { get; set; }
    public string? RefreshToken { get; set; }
    public GetUserModel? User { get; set; }
}