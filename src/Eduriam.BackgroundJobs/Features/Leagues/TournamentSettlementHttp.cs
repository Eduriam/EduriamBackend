using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Eduriam.BackgroundJobs.Common;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal static class TournamentSettlementHttp
{
    public static async Task PostAsync(IHttpClientFactory httpClientFactory, TournamentSettlementPayload payload,
        InternalApiSettings settings, CancellationToken cancellationToken)
    {
        if (!payload.HasAny)
            return;

        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            throw new InvalidOperationException(
                "BackgroundJobs:InternalApi:BaseUrl is required when a tournament closes with settlement effects.");
        }

        if (string.IsNullOrEmpty(settings.ClientId))
        {
            throw new InvalidOperationException(
                "BackgroundJobs:InternalApi:ClientId is required when a tournament closes with settlement effects.");
        }

        if (string.IsNullOrEmpty(settings.ClientSecret))
        {
            throw new InvalidOperationException(
                "BackgroundJobs:InternalApi:ClientSecret is required when a tournament closes with settlement effects.");
        }

        var client = httpClientFactory.CreateClient();

        var accessToken = await RequestAccessTokenAsync(client, settings, cancellationToken);

        var url = $"{settings.BaseUrl.TrimEnd('/')}/api/internal/tournaments/settlement";
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(payload);
        BackgroundJobRun.ApplyOutboundHeadersTo(request);

        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.NoContent)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"Tournament settlement API returned {(int)response.StatusCode}: {body}");
        }
    }

    private static async Task<string> RequestAccessTokenAsync(HttpClient client, InternalApiSettings settings,
        CancellationToken cancellationToken)
    {
        var tokenUrl = $"{settings.BaseUrl.TrimEnd('/')}/api/internal/auth/token";
        using var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
        request.Content = JsonContent.Create(new ClientCredentialsRequest(settings.ClientId, settings.ClientSecret));
        BackgroundJobRun.ApplyOutboundHeadersTo(request);

        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"Internal auth token endpoint returned {(int)response.StatusCode}: {body}");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<AccessTokenResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Internal auth token response was empty.");

        if (string.IsNullOrEmpty(tokenResponse.AccessToken))
            throw new InvalidOperationException("Internal auth token response did not contain accessToken.");

        return tokenResponse.AccessToken;
    }

    private sealed record ClientCredentialsRequest(
        [property: JsonPropertyName("clientId")] string ClientId,
        [property: JsonPropertyName("clientSecret")] string ClientSecret);

    private sealed record AccessTokenResponse(
        [property: JsonPropertyName("accessToken")] string? AccessToken);
}
