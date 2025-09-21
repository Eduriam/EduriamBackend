namespace Eduriam.Application.Options;

public class EmailOptions
{
    public const string SectionName = "Email";

    public string Address { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Host { get; set; } = default!;
    public int Port { get; set; }
    public string ResetPasswordUrl { get; set; } = default!;
    public string ChangeEmailUrl { get; set; } = default!;
}
