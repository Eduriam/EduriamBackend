namespace Eduriam.Application.Options;

public class EmailOptions
{
    public const string SectionName = "EmailSettings";

    public string SenderName { get; set; } = default!;
    public string SenderEmail { get; set; } = default!;
    public string ApiKey { get; set; } = default!;
}
