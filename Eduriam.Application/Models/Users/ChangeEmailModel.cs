using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Users;

public class ChangeEmailModel
{
    [Required]
    public string NewEmail { get; set; } = default!;
}
