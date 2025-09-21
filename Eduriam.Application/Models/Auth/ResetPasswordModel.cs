using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class ResetPasswordModel
{
    [Required]
    public string Email { get; set; } = default!;
}