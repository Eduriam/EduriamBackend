using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class ChangePasswordModel
{
    [Required]
    public string ResetToken { get; set; } = default!;
    [Required]
    public string Email { get; set; } = default!;
    [Required]
    public string Password { get; set; } = default!;
}