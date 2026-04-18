using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Eduriam.BackgroundJobs.Common;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal static class TournamentSettlementHttp
{
    private const string SharedSecretHeaderName = "ApiKey";

    private static readonly HttpClient HttpClient = new();

    public static async Task PostAsync(TournamentSettlementPayload payload, InternalApiSettings settings,
        CancellationToken cancellationToken)
    {
        if (!payload.HasAny)
            return;

        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            throw new InvalidOperationException(
                "BackgroundJobs:InternalApi:BaseUrl is required when a tournament closes with settlement effects.");
        }

        if (string.IsNullOrEmpty(settings.SharedSecret))
        {
            throw new InvalidOperationException(
                "BackgroundJobs:InternalApi:SharedSecret is required when a tournament closes with settlement effects.");
        }

        var url = $"{settings.BaseUrl.TrimEnd('/')}/api/internal/tournaments/settlement";
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.TryAddWithoutValidation(SharedSecretHeaderName, settings.SharedSecret);


        request.Content = JsonContent.Create(value);
        using var response =  client.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.NoContent)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"Tournament settlement API returned {(int)response.StatusCode}: {body}");
        }
    }
}
