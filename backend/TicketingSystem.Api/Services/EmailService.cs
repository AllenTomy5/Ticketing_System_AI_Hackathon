using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using TicketingSystem.Api.Options;

namespace TicketingSystem.Api.Services;

public class EmailService : IEmailService
{
    private readonly SmtpOptions _smtp;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpOptions> smtp, ILogger<EmailService> logger)
    {
        _smtp = smtp.Value;
        _logger = logger;
    }

    public async Task SendVerificationEmailAsync(string toEmail, string verificationLink, CancellationToken ct = default)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_smtp.From));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Verify your email";
        message.Body = new BodyBuilder
        {
            HtmlBody =
                $"""
                <p>Welcome to the Ticketing System.</p>
                <p>Please verify your email by clicking the link below (valid for 24 hours):</p>
                <p><a href="{verificationLink}">Verify my email</a></p>
                <p>If the link doesn't work, copy this URL into your browser:<br>{verificationLink}</p>
                """,
            TextBody =
                $"Welcome to the Ticketing System.\n\n" +
                $"Verify your email (valid 24h): {verificationLink}",
        }.ToMessageBody();

        using var client = new SmtpClient();
        var socketOptions = _smtp.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;

        await client.ConnectAsync(_smtp.Host, _smtp.Port, socketOptions, ct);

        // Only authenticate when a username is configured. Mailpit (dev) and
        // relay1.dataart.com (prod, @dataart.com recipients) both accept unauthenticated.
        if (!string.IsNullOrWhiteSpace(_smtp.Username))
        {
            await client.AuthenticateAsync(_smtp.Username, _smtp.Password, ct);
        }

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);

        _logger.LogInformation("Verification email sent to {Email}", toEmail);
    }
}
