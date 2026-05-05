using Eduriam.Application.Services;

namespace Eduriam.Api.IntegrationTests.TestDoubles;

public sealed class TestEmailService : IEmailService
{
    private readonly object _lock = new();

    public RegistrationEmail? LastRegistrationEmail { get; private set; }
    public ForgottenPasswordEmail? LastForgottenPasswordEmail { get; private set; }
    public ChangeEmailEmail? LastChangeEmailEmail { get; private set; }

    public Task SendRegistrationEmailAsync(int userId, string email, string confirmationToken)
    {
        lock (_lock)
        {
            LastRegistrationEmail = new RegistrationEmail(userId, email, confirmationToken);
        }

        return Task.CompletedTask;
    }

    public Task SendForgottenPasswordEmailAsync(int userId, string email, string token)
    {
        lock (_lock)
        {
            LastForgottenPasswordEmail = new ForgottenPasswordEmail(userId, email, token);
        }

        return Task.CompletedTask;
    }

    public Task SendChangeEmailAsync(int userId, string currentEmail, string newEmail, string token)
    {
        lock (_lock)
        {
            LastChangeEmailEmail = new ChangeEmailEmail(userId, currentEmail, newEmail, token);
        }

        return Task.CompletedTask;
    }

    public Task SendExternalRegistrationEmailAsync(string email, string firstName)
        => Task.CompletedTask;

    public void Clear()
    {
        lock (_lock)
        {
            LastRegistrationEmail = null;
            LastForgottenPasswordEmail = null;
            LastChangeEmailEmail = null;
        }
    }

    public sealed record RegistrationEmail(int UserId, string Email, string ConfirmationToken);
    public sealed record ForgottenPasswordEmail(int UserId, string Email, string Token);
    public sealed record ChangeEmailEmail(int UserId, string CurrentEmail, string NewEmail, string Token);
}

