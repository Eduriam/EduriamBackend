using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Users;

public class ChangeEmailModel
{
    [Required]
    [EmailAddress]
    public string NewEmail { get; set; } = default!;
}
