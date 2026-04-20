namespace Eduriam.BackgroundJobs.Common;

internal sealed class AppSecrets
{
    private const string InternalApiClientSecretEnvironmentVariable = "InternalApiClientSecret";
    private const string FirebaseServiceAccountJsonEnvironmentVariable = "FirebaseServiceAccountJson";

    public string InternalApiClientSecret { get; init; } = default!;
    public string FirebaseServiceAccountJson { get; init; } = default!;

    public static AppSecrets Load()
        => new()
        {
            InternalApiClientSecret = GetRequiredEnvironmentVariable(InternalApiClientSecretEnvironmentVariable),
            FirebaseServiceAccountJson = GetRequiredEnvironmentVariable(FirebaseServiceAccountJsonEnvironmentVariable),
        };

    private static string GetRequiredEnvironmentVariable(string key)
        => Environment.GetEnvironmentVariable(key)
            ?? throw new InvalidOperationException($"Missing required environment variable '{key}'.");
}
