using brevo_csharp.Api;
using brevo_csharp.Model;
using System.Text;
using Eduriam.Application.Options;
using Eduriam.Resources.Resources;
using Microsoft.AspNetCore.WebUtilities;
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

    public async Task SendForgottenPasswordEmailAsync(int userId, string email, string token)
    {
        var encodedToken = EncodeIdentityTokenForUrl(token);
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.ForgottenPasswordPath)
        {
            Query = $"resetToken={Uri.EscapeDataString(encodedToken)}&userId={userId}"
        }.Uri.ToString();

        var subject = EmailTemplates.ForgottenPasswordSubject;
        var body = string.Format(EmailTemplates.ForgottenPasswordBody, uri);
        var htmlBody = string.Format(EmailTemplates.ForgottenPasswordHtmlBody, uri);

        await SendEmailAsync(email, subject, body, htmlBody);
    }

    public async Task SendChangeEmailAsync(int userId, string currentEmail, string newEmail, string token)
    {
        var encodedToken = EncodeIdentityTokenForUrl(token);
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.ChangeEmailPath)
        {
            Query = $"token={Uri.EscapeDataString(encodedToken)}&userId={userId}&newEmail={Uri.EscapeDataString(newEmail)}"
        }.Uri.ToString();

        var subject = EmailTemplates.EmailChangeSubject;
        var body = string.Format(EmailTemplates.EmailChangeBody, currentEmail, newEmail, uri);
        var htmlBody = string.Format(EmailTemplates.EmailChangeHtmlBody, currentEmail, newEmail, uri);

        await SendEmailAsync(newEmail, subject, body, htmlBody);
    }

    public Task SendRegistrationEmailAsync(int userId, string email, string confirmationToken)
    {
        var encodedToken = EncodeIdentityTokenForUrl(confirmationToken);
        var uri = new UriBuilder(_frontendOptions.BaseUrl + _frontendOptions.RegistrationConfirmationPath)
        {
            Query = $"confirmationToken={Uri.EscapeDataString(encodedToken)}&userId={userId}"
        }.Uri.ToString();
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

    private static string EncodeIdentityTokenForUrl(string token)
        => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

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
