using GymManagement.Helpers;
using GymManagement.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagement.Services;

// Sends email through Gmail SMTP with MailKit (port 587 + STARTTLS).
public class MailService : IMailService
{
    private readonly MailSettings _settings;

    public MailService(IOptions<MailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (!_settings.IsConfigured)
        {
            throw new InvalidOperationException(
                "MailSettings:Email / MailSettings:Password are not set (User Secrets).");
        }

        // 1. The letter: MimeMessage (From/To are lists, so Add, not =)
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
        mail.To.Add(MailboxAddress.Parse(message.To));
        mail.Subject = message.Subject;
        mail.Body = new TextPart("html") { Text = message.HtmlBody };

        // 2. The postman: MailKit's SmtpClient (not System.Net.Mail's), disposed when done
        using var smtp = new SmtpClient();
        var security = _settings.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
        await smtp.ConnectAsync(_settings.Host, _settings.Port, security, ct);
        await smtp.AuthenticateAsync(_settings.Email, _settings.Password, ct);  // Gmail App Password
        await smtp.SendAsync(new MailKit.SendRequest(mail), ct);   // MailKit 5: messages go in a SendRequest
        await smtp.DisconnectAsync(true, ct);
    }
}
