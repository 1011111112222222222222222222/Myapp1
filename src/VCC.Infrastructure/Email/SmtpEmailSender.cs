using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VCC.Application.Common;

namespace VCC.Infrastructure.Email;

public class SmtpEmailSender(IConfiguration cfg, ILogger<SmtpEmailSender> log) : IEmailSender
{
    public async Task<EmailSendResult> SendAsync(string to, string subject, string htmlBody, CancellationToken ct)
    {
        var host = cfg["Smtp:Host"]?.Trim();
        if (string.IsNullOrWhiteSpace(host)) host = cfg["SMTP_HOST"]?.Trim();
        if (string.IsNullOrWhiteSpace(host)) return new("skipped", "SMTP chưa được cấu hình.");
        try
        {
            var user = cfg["Smtp:User"]?.Trim();
            if (string.IsNullOrWhiteSpace(user)) user = cfg["SMTP_USER"]?.Trim();
            var password = cfg["Smtp:Password"];
            if (string.IsNullOrWhiteSpace(password)) password = cfg["SMTP_PASS"];
            var from = cfg["Smtp:From"]?.Trim();
            if (string.IsNullOrWhiteSpace(from)) from = cfg["MAIL_FROM"]?.Trim();
            if (string.IsNullOrWhiteSpace(from)) from = "Vietcold Chain <no-reply@vietcoldchain.vn>";

            var port = cfg.GetValue("Smtp:Port", 587);
            if (cfg["SMTP_PORT"] is { } smtpPort && int.TryParse(smtpPort, out var envPort)) port = envPort;

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = cfg.GetValue("Smtp:EnableSsl", true),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Timeout = 30000
            };
            if (!string.IsNullOrWhiteSpace(user))
                client.Credentials = new NetworkCredential(user, password);

            using var msg = new MailMessage
            {
                From = ParseFromAddress(from),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };
            msg.To.Add(to);
            await client.SendMailAsync(msg, ct);
            return new("sent", null);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Send mail failed to {To}", to);
            return new("failed", ex.Message);
        }
    }

    private static MailAddress ParseFromAddress(string value)
    {
        try { return new MailAddress(value); }
        catch
        {
            return new MailAddress("no-reply@vietcoldchain.vn", "Vietcold Chain (VCC)");
        }
    }
}
