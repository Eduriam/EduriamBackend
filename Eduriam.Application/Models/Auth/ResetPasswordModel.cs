using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class ResetPasswordModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
}
