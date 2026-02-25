using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class ClientCredentialsModel
{
    [Required]
    public string ClientId { get; set; } = default!;

    [Required]
    public string ClientSecret { get; set; } = default!;
}
