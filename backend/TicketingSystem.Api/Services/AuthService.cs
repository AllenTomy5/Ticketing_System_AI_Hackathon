using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;

    public AuthService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken ct = default)
    {
        var normalizedEmail = NormalizeEmail(email);

        if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
        {
            return RegisterResult.Duplicate;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            // Isopoh's default hash uses HybridAddressing == Argon2id.
            PasswordHash = Argon2.Hash(password),
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // A concurrent registration may have inserted the same email between our
            // pre-check and save (unique index violation). Confirm and report as duplicate;
            // otherwise the failure is unexpected and should surface.
            _db.Entry(user).State = EntityState.Detached;
            if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
            {
                return RegisterResult.Duplicate;
            }
            throw;
        }

        return RegisterResult.Ok(user);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
