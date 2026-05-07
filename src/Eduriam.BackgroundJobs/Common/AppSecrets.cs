using System.Text.Json;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class AppSecrets
{
    private const string AppSecretsJsonEnvironmentVariable = "AppSecretsJson";

    public InternalApiSection InternalApi { get; init; } = new();
    public string FirebaseServiceAccountJson { get; init; } = default!;

    public static AppSecrets Load()
    {
        var appSecretsJson = Environment.GetEnvironmentVariable(AppSecretsJsonEnvironmentVariable)!;

        var parsed = JsonSerializer.Deserialize<AppSecretsPayload>(appSecretsJson);
        var internalApi = parsed!.InternalApi ?? throw new InvalidOperationException("AppSecretsJson.InternalApi is required.");

        return new AppSecrets
        {
            InternalApi = internalApi,
            FirebaseServiceAccountJson = parsed.FirebaseServiceAccountJson,
        };

    }

    internal sealed record InternalApiSection
    {
        public string ClientId { get; init; } = default!;
        public string ClientSecret { get; init; } = default!;
    }

    private sealed record AppSecretsPayload
    {
        public InternalApiSection InternalApi { get; init; } = default!;
        public string FirebaseServiceAccountJson { get; init; } = default!;
    }
}
