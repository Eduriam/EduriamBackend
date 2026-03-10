using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class AuthCodeExchangeModel
{
    [Required]
    public string Code { get; set; } = default!;
}
