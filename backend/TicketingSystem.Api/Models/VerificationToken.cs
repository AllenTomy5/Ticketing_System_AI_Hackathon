namespace TicketingSystem.Api.Models;

/// <summary>
/// A single-use email-verification token. Created on registration and on resend.
/// Valid while <see cref="IsUsed"/> is false and <see cref="ExpiresAt"/> is in the future.
/// Resending invalidates all previously-issued unused tokens for the user.
/// </summary>
public class VerificationToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; }

    /// <summary>URL-safe random token embedded in the verification link.</summary>
    public required string Token { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    public DateTime CreatedAt { get; set; }
}
