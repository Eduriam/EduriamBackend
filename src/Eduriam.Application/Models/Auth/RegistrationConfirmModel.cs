using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class RegistrationConfirmModel
{
    [Required]
    public int UserId { get; set; }
    [Required]
    public string ConfirmationToken { get; set; } = default!;
}
