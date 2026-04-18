namespace Eduriam.BackgroundJobs.Common;

internal sealed class InternalApiSettings
{
    public string BaseUrl { get; init; } = string.Empty;
    public string SharedSecret { get; init; } = string.Empty;
}
