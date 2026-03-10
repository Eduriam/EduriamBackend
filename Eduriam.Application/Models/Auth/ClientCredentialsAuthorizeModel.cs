using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Auth;

public class ClientCredentialsAuthorizeModel
{
    [Required]
    public string ClientId { get; set; } = default!;

    [Required]
    public string ClientSecret { get; set; } = default!;
}
