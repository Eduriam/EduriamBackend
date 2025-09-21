using Eduriam.Application.Config;
using Eduriam.Application.Exceptions.Auth;
using Microsoft.Extensions.Options;
using System.Net.Mail;

namespace Eduriam.Application.Helpers;

public class EmailService(IOptions<EmailSettings> configuration)
{
    private readonly EmailSettings _configuration = configuration.Value;

    public void SendEmailPasswordReset(string userEmail, string token)
    {
        var builder = new UriBuilder(_configuration.ResetPasswordUrl)
        {
            Query = "resetToken=" + Uri.EscapeDataString(token) + "&email=" + Uri.EscapeDataString(userEmail)
        };
        var link = builder.ToString();

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_configuration.Address),
            Subject = "Password Reset",
            IsBodyHtml = true,
            Body = link
        };

        mailMessage.To.Add(new MailAddress(userEmail));


        var client = new SmtpClient
        {
            Credentials = new System.Net.NetworkCredential(_configuration.Address, _configuration.Password),
            Host = _configuration.Host,
            Port = _configuration.Port,
            EnableSsl = true
        };

        try
        {
            client.Send(mailMessage);
        }
        catch (Exception)
        {
            throw new EmailErrorException("Oops, something went wrong while sending the e-mail.");
        }
    }

    public void SendEmailChangeEmail(string oldEmail, string newEmail, string token)
    {
        var builder = new UriBuilder(_configuration.ChangeEmailUrl)
        {
            Query = "token=" + Uri.EscapeDataString(token) + "&oldEmail=" + Uri.EscapeDataString(oldEmail) + "&newEmail=" + Uri.EscapeDataString(newEmail)
        };
        var link = builder.ToString();

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_configuration.Address),
            Subject = "Confirm Email Change",
            IsBodyHtml = true,
            Body = link
        };

        mailMessage.To.Add(new MailAddress(newEmail));       

        var client = new SmtpClient
        {
            Credentials = new System.Net.NetworkCredential(_configuration.Address, _configuration.Password),
            Host = _configuration.Host,
            Port = _configuration.Port,
            EnableSsl = true
        };

        try
        {
            client.Send(mailMessage);
        }
        catch (Exception)
        {
            throw new EmailErrorException("Oops, something went wrong while sending the e-mail.");
        }
    }
}
