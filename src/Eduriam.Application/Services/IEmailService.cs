namespace Eduriam.Application.Services;

public interface IEmailService
{
    Task SendEmailChangeEmailAsync(int userId, string newEmail, string token);
    Task SendEmailForgottenPasswordAsync(int userId, string email, string token);
    Task SendRegistrationEmailAsync(int userId, string email, string confirmationToken);
    Task SendExternalRegistrationEmailAsync(string email, string firstName);
}
