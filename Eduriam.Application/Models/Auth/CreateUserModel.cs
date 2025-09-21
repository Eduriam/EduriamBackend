using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class CreateUserModel
{
    [Required]
    public string Username { get; set; } = default!;

    [Required]
    public string Password { get; set; } = default!;

    [Required]
    public string Email { get; set; } = default!;
}