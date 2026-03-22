using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Users;

public class ChangeEmailConfirmModel
{
    [Required]
    public string Token { get; set; } = default!;
    [Required]
    public int UserId { get; set; }
    [Required]
    [EmailAddress]
    public string NewEmail { get; set; } = default!;
}
