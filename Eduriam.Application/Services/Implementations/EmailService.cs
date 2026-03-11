using brevo_csharp.Api;
using brevo_csharp.Model;
using Eduriam.Application.Options;
using Eduriam.Resources.Resources;
using Microsoft.Extensions.Options;
using Task = System.Threading.Tasks.Task;

namespace Eduriam.Application.Services.Implementations;

public class EmailService : IEmailService
{
    private const string ApiKey = "api-key";
    private readonly EmailOptions _emailOptions;
    private readonly FrontendOptions _frontendOptions;

    public EmailService(IOptions<EmailOptions> emailOptions, IOptions<FrontendOptions> frontendOptions)
    {
        _emailOptions = emailOptions.Value;
        _frontendOptions = frontendOptions.Value;
        brevo_csharp.Client.Configuration.Default.AddApiKey(ApiKey, _emailOptions.ApiKey);
    }

    public async Task SendEmailForgottenPasswordAsync(string email, string token)
    {
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.ForgottenPasswordPath)
        {
            Query = $"resetToken={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(email)}"
        }.ToString();

        var subject = EmailTemplates.ForgottenPasswordSubject;
        var body = string.Format(EmailTemplates.ForgottenPasswordBody, uri);
        var htmlBody = string.Format(EmailTemplates.ForgottenPasswordHtmlBody, uri);

        await SendEmailAsync(email, subject, body, htmlBody);
    }

    public async Task SendEmailChangeEmailAsync(string oldEmail, string newEmail, string token)
    {
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.ChangeEmailPath)
        {
            Query = $"token={Uri.EscapeDataString(token)}&oldEmail={Uri.EscapeDataString(oldEmail)}" +
                $"&newEmail={Uri.EscapeDataString(newEmail)}"
        }.ToString();

        var subject = EmailTemplates.EmailChangeSubject;
        var body = string.Format(EmailTemplates.EmailChangeBody, oldEmail, newEmail, uri);
        var htmlBody = string.Format(EmailTemplates.EmailChangeHtmlBody, oldEmail, newEmail, uri);

        await SendEmailAsync(newEmail, subject, body, htmlBody);
    }

    public Task SendRegistrationEmailAsync(string email, string confirmationToken)
    {
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.RegistrationConfirmationPath)
        {
            Query = $"confirmationToken={Uri.EscapeDataString(confirmationToken)}&email={Uri.EscapeDataString(email)}"
        }.ToString();
        var subject = EmailTemplates.RegistrationSubject;
        var body = string.Format(EmailTemplates.RegistrationBody, uri);
        var htmlBody = string.Format(EmailTemplates.RegistrationHtmlBody, uri);
        return SendEmailAsync(email, subject, body, htmlBody);
    }

    public Task SendExternalRegistrationEmailAsync(string email, string firstName)
    {
        var frontendUrl = _frontendOptions.BaseUrl;
        var subject = EmailTemplates.ExternalRegistrationSubject;
        var body = string.Format(EmailTemplates.ExternalRegistrationBody, firstName, frontendUrl);
        var htmlBody = string.Format(EmailTemplates.ExternalRegistrationHtmlBody, firstName, frontendUrl);
        return SendEmailAsync(email, subject, body, htmlBody);
    }


    private async Task SendEmailAsync(string recipient, string subject, string body, string? htmlBody = null)
    {

        var apiInstance = new TransactionalEmailsApi();
        var sendSmtpEmail = new SendSmtpEmail
        {
            Sender = new SendSmtpEmailSender
            {
                Email = _emailOptions.SenderEmail,
                Name = _emailOptions.SenderName
            },
            To =
            [
                new(email: recipient)
            ],
            Subject = subject,
            TextContent = body
        };

        if (!string.IsNullOrEmpty(htmlBody))
            sendSmtpEmail.HtmlContent = htmlBody;

        await apiInstance.SendTransacEmailAsync(sendSmtpEmail);
    }
}
