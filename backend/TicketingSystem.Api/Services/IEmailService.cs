namespace TicketingSystem.Api.Services;

public interface IEmailService
{
    /// <summary>Sends the account-verification email containing the verification link.</summary>
    Task SendVerificationEmailAsync(string toEmail, string verificationLink, CancellationToken ct = default);
}
