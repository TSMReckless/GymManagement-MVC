namespace GymManagement.Services.Interfaces;

// To, Subject and an HTML body: everything a caller decides. From/SMTP come from MailSettings.
public record EmailMessage(string To, string Subject, string HtmlBody);

public interface IMailService
{
    // Throws when the email can't be sent; callers decide what the user sees
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}
