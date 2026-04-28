namespace Eduriam.Application.Models.Auth;

internal sealed class GoogleIdTokenClaims
{
    public string GoogleId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool EmailVerified { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
}

