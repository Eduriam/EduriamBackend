using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Auth;

public class RegisterUserModel
{
    [Required]
    [MaxLength(User.UserNameMaxLength)]
    public string UserName { get; set; } = default!;
    [Required]
    [EmailAddress]
    [MaxLength(User.EmailMaxLength)]
    public string Email { get; set; } = default!;
    [Required]
    [MaxLength(User.PasswordMaxLength)]
    public string Password { get; set; } = default!;
    [Required]
    [MaxLength(User.FirstNameMaxLength)]
    public string FirstName { get; set; } = default!;
    [Required]
    [MaxLength(User.LastNameMaxLength)]
    public string LastName { get; set; } = default!;
}
