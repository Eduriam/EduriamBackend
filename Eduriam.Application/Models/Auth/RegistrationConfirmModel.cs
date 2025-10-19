using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class RegistrationConfirmModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
    [Required]
    public string ConfirmationToken { get; set; } = default!;
}
