namespace Eduriam.Application.Config;

public class EmailSettings
{
    public string Address { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Host { get; set; } = default!;
    public int Port { get; set; }
    public string ResetPasswordUrl { get; set; } = default!;
    public string ChangeEmailUrl { get; set; } = default!;
}
