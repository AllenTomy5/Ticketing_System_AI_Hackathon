namespace TicketingSystem.Api.Options;

/// <summary>
/// SMTP configuration, populated from flat SMTP_* environment variables (see .env).
/// When <see cref="Username"/> is empty the client does not authenticate — this
/// supports both Mailpit (dev) and relay1.dataart.com (prod, @dataart.com recipients).
/// </summary>
public class SmtpOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string From { get; set; } = "noreply@ticketing.local";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool UseSsl { get; set; }
}
