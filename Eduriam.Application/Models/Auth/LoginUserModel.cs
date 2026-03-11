using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Auth;

public class LoginUserModel
{
    [Required]
    [EmailAddress]
    [MaxLength(User.EmailMaxLength)]
    public string Email { get; set; } = default!;
    [Required]
    [MaxLength(User.PasswordMaxLength)]
    public string Password { get; set; } = default!;
}
