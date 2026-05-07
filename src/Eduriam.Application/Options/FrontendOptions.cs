namespace Eduriam.Application.Options;
public class FrontendOptions
{
    public const string SectionName = "Frontend";

    public string BaseUrl { get; set; } = default!;
    public string RegistrationConfirmationPath { get; set; } = default!;
    public string ForgottenPasswordPath { get; set; } = default!;
    public string ChangeEmailPath { get; set; } = default!;
    public string LoginCallbackPath { get; set; } = default!;
}
