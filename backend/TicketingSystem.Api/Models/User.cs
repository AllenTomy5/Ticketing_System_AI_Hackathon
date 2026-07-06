namespace TicketingSystem.Api.Models;

/// <summary>
/// An application user. Created in an unverified state (M1.1); email verification
/// flips <see cref="IsEmailVerified"/> to true (M1.2). Never hard-deleted.
/// </summary>
public class User
{
    public Guid Id { get; set; }

    /// <summary>Normalized to lowercase on registration. Unique across all users.</summary>
    public required string Email { get; set; }

    /// <summary>Argon2id encoded hash (never plaintext).</summary>
    public required string PasswordHash { get; set; }

    public bool IsEmailVerified { get; set; }

    public DateTime CreatedAt { get; set; }
}
