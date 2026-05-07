namespace Eduriam.Application.Models.Users;

public class RefreshTokenRespModel
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}
