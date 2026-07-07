using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Services;

public interface IAuthService
{
    /// <summary>
    /// Registers a new user with an Argon2id-hashed password, in an unverified state,
    /// then issues a verification token and sends the verification email.
    /// Returns <see cref="RegisterResult.Duplicate"/> if the email is already taken.
    /// </summary>
    Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken ct = default);

    /// <summary>
    /// Validates a verification token. On success, marks it used and sets the user's
    /// email as verified. Fails if the token is unknown, already used, or expired.
    /// </summary>
    Task<VerifyEmailResult> VerifyEmailAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Invalidates any outstanding tokens for the email and issues+sends a fresh one.
    /// Silently no-ops for unknown or already-verified emails (no user enumeration).
    /// </summary>
    Task ResendVerificationAsync(string email, CancellationToken ct = default);

    /// <summary>
    /// Validates credentials. Returns the user on success; distinguishes invalid
    /// credentials (unknown email or wrong password) from an unverified account.
    /// </summary>
    Task<LoginResult> LoginAsync(string email, string password, CancellationToken ct = default);

    /// <summary>Looks up a user by id (for the authenticated /me endpoint).</summary>
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
}

/// <summary>Outcome of a registration attempt.</summary>
public record RegisterResult(bool Succeeded, User? User)
{
    public static RegisterResult Duplicate { get; } = new(false, null);
    public static RegisterResult Ok(User user) => new(true, user);
}

/// <summary>Outcome of an email-verification attempt.</summary>
public enum VerifyEmailResult
{
    Success,
    InvalidOrExpired,
}

/// <summary>Outcome of a login attempt.</summary>
public record LoginResult(LoginStatus Status, User? User)
{
    public static LoginResult InvalidCredentials { get; } = new(LoginStatus.InvalidCredentials, null);
    public static LoginResult Unverified { get; } = new(LoginStatus.Unverified, null);
    public static LoginResult Ok(User user) => new(LoginStatus.Success, user);
}

public enum LoginStatus
{
    Success,
    InvalidCredentials,
    Unverified,
}
