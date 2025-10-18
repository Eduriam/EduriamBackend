namespace Eduriam.Application.Options;

public class EmailOptions
{
    public const string SectionName = "Email";

    public string SenderName { get; set; } = default!;
    public string SenderEmail { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Host { get; set; } = default!;
    public int Port { get; set; }
    public string ApiKey { get; set; } = default!;
}
