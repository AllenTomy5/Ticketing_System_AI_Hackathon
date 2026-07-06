using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Services;

public interface IAuthService
{
    /// <summary>
    /// Registers a new user with an Argon2id-hashed password, in an unverified state.
    /// Returns <see cref="RegisterResult.Duplicate"/> if the email is already taken.
    /// </summary>
    Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken ct = default);
}

/// <summary>Outcome of a registration attempt.</summary>
public record RegisterResult(bool Succeeded, User? User)
{
    public static RegisterResult Duplicate { get; } = new(false, null);
    public static RegisterResult Ok(User user) => new(true, user);
}
