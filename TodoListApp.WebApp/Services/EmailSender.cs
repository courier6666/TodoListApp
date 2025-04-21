using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using TodoListApp.WebApp.Options;

namespace TodoListApp.WebApp.Services;

public class EmailSender : IEmailSender
{
    private readonly EmailSettings emailSettings;

    public EmailSender(IOptions<EmailSettings> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        this.emailSettings = options.Value;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        await Task.Run(() =>
        {
            MailMessage message = new MailMessage
            {
                From = new MailAddress(this.emailSettings.FromEmail),
                Subject = subject,
                Body = htmlMessage,
            };
            message.To.Add(email);

            using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
            {
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(this.emailSettings.FromEmail, this.emailSettings.Password),
                EnableSsl = true,
            };

            smtpClient.Send(message);
        });
    }
}
