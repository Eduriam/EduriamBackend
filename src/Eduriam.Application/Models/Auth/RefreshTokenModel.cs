using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class RefreshTokenModel
{
    [Required]
    public string RefreshToken { get; set; } = default!;
}
