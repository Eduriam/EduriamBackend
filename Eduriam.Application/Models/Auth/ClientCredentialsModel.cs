using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class ClientCredentialsModel
{
    [Required]
    public string ClientId { get; set; } = default!;

    [Required]
    public string ClientSecret { get; set; } = default!;
}
