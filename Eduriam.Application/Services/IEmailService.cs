namespace Eduriam.Application.Services;

public interface IEmailService
{
    Task SendEmailChangeEmailAsync(string oldEmail, string newEmail, string token);
    Task SendEmailForgottenPasswordAsync(string email, string token);
    Task SendRegistrationEmailAsync(string email, string confirmationToken);
    Task SendExternalRegistrationEmailAsync(string email, string firstName);
}
