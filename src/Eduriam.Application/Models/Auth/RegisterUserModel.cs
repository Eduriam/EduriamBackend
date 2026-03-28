using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Auth;

public class RegisterUserModel
{
    [Required]
    [EmailAddress]
    [MaxLength(User.EmailMaxLength)]
    public string Email { get; set; } = default!;
    [Required]
    [MaxLength(User.UserNameMaxLength)]
    public string UserName { get; set; } = default!;
    [Required]
    [MaxLength(User.PasswordMaxLength)]
    public string Password { get; set; } = default!;
}
