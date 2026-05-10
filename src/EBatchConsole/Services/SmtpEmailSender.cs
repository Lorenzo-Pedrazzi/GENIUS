using System.Net;
using System.Net.Mail;
using EBatchConsole.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EBatchConsole.Services;

public class SmtpOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool UseSsl { get; set; } = false;
    public string FromAddress { get; set; } = "noreply@elettrondata.it";
    public string FromName { get; set; } = "EBATCH Console";
}

/// <summary>
/// Implementazione SMTP per IEmailSender&lt;ApplicationUser&gt; (Identity)
/// e per l'invio email applicative (solleciti, inviti).
/// In sviluppo usa MailHog su localhost:1025 — l'UI è su http://localhost:8025.
/// </summary>
public class SmtpEmailSender(
    IOptions<SmtpOptions> options,
    ILogger<SmtpEmailSender> logger)
    : IEmailSender<ApplicationUser>, IAppEmailSender
{
    private readonly SmtpOptions _opt = options.Value;

    public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink) =>
        SendAsync(email, "Conferma il tuo account EBATCH",
            $"<p>Per confermare il tuo account EBATCH clicca il link sottostante:</p>" +
            $"<p><a href=\"{confirmationLink}\">Conferma account</a></p>");

    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
        SendAsync(email, "Reimposta la tua password EBATCH",
            $"<p>Per reimpostare la password clicca il link sottostante:</p>" +
            $"<p><a href=\"{resetLink}\">Reimposta password</a></p>");

    public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
        SendAsync(email, "Codice di reset password EBATCH",
            $"<p>Il tuo codice di reset password è: <code>{resetCode}</code></p>");

    public Task SendAsync(string toAddress, string subject, string htmlBody, string? cc = null) =>
        SendAsync(toAddress, subject, htmlBody, cc, null, null);

    public async Task SendAsync(string toAddress, string subject, string htmlBody, string? cc, byte[]? attachmentBytes, string? attachmentName)
    {
        try
        {
            using var msg = new MailMessage
            {
                From = new MailAddress(_opt.FromAddress, _opt.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
            };
            msg.To.Add(toAddress);
            if (!string.IsNullOrWhiteSpace(cc))
                msg.CC.Add(cc);
            if (attachmentBytes is not null && attachmentBytes.Length > 0 && !string.IsNullOrEmpty(attachmentName))
            {
                var ms = new MemoryStream(attachmentBytes);
                msg.Attachments.Add(new System.Net.Mail.Attachment(ms, attachmentName, "application/pdf"));
            }

            using var client = new SmtpClient(_opt.Host, _opt.Port)
            {
                EnableSsl = _opt.UseSsl,
                Credentials = string.IsNullOrEmpty(_opt.Username)
                    ? null
                    : new NetworkCredential(_opt.Username, _opt.Password),
            };
            await client.SendMailAsync(msg);
            logger.LogInformation("Email inviata a {To}: {Subject}{Attach}",
                toAddress, subject, attachmentName is null ? "" : $" + allegato {attachmentName}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Invio email fallito a {To}", toAddress);
        }
    }
}

/// <summary>Astrazione per l'invio di email applicative (separata da Identity).</summary>
public interface IAppEmailSender
{
    Task SendAsync(string toAddress, string subject, string htmlBody, string? cc = null);
    Task SendAsync(string toAddress, string subject, string htmlBody, string? cc, byte[]? attachmentBytes, string? attachmentName);
}
