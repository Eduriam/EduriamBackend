namespace Eduriam.Application.Models.Users;

public class AuthResponseModel
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}
