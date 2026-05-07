using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.Auth;

internal sealed class GoogleTokenResponse
{
    [JsonPropertyName("id_token")]
    public string IdToken { get; set; } = default!;

    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = default!;
}

