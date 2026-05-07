namespace Eduriam.Application.Services;

public interface IEmailService
{
    Task SendChangeEmailAsync(int userId, string currentEmail, string newEmail, string token);
    Task SendForgottenPasswordEmailAsync(int userId, string email, string token);
    Task SendRegistrationEmailAsync(int userId, string email, string confirmationToken);
    Task SendExternalRegistrationEmailAsync(string email, string firstName);
}
