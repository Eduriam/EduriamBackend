namespace Eduriam.Application.Services.Contracts;

public interface IEmailService
{
    Task SendEmailChangeEmailAsync(string oldEmail, string newEmail, string token);
    Task SendEmailForgottenPasswordAsync(string userEmail, string token);
}