namespace Eduriam.Application.Options;

public sealed class InternalOptions
{
    public const string SectionName = "Internal";
    public const string SharedSecretHeaderName = "ApiKey";

    public string SharedSecret { get; set; } = string.Empty;
}
