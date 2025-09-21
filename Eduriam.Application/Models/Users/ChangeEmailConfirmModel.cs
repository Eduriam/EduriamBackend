using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Users;

public class ChangeEmailConfirmModel
{
    [Required]
    public string Token { get; set; } = default!;
    [Required]
    public string OldEmail { get; set; } = default!;
    [Required]
    public string NewEmail { get; set; } = default!;
}