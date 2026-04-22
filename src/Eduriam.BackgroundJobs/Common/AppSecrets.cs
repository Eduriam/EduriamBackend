namespace Eduriam.BackgroundJobs.Common;
using System.Text.Json;

internal sealed class AppSecrets
{
    private const string AppSecretsJsonEnvironmentVariable = "AppSecretsJson";

    public string InternalApiClientSecret { get; init; } = default!;
    public string FirebaseServiceAccountJson { get; init; } = default!;

    public static AppSecrets Load()
    {
        var appSecretsJson = Environment.GetEnvironmentVariable(AppSecretsJsonEnvironmentVariable)!;

        var parsed = JsonSerializer.Deserialize<AppSecretsPayload>(appSecretsJson);
        return new AppSecrets
        {
            InternalApiClientSecret = parsed!.InternalApiClientSecret,
            FirebaseServiceAccountJson = parsed!.FirebaseServiceAccountJson,
        };

    }

    private sealed record AppSecretsPayload
    {
        public string InternalApiClientSecret { get; init; } = default!;
        public string FirebaseServiceAccountJson { get; init; } = default!;
    }
}
