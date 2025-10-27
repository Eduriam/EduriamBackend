using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class LoginUserModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
    [Required]
    public string Password { get; set; } = default!;
}