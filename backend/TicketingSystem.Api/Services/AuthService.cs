using System.Security.Cryptography;
using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Services;

public class AuthService : IAuthService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);

    private readonly ApplicationDbContext _db;
    private readonly IEmailService _emailService;
    private readonly string _appBaseUrl;

    public AuthService(ApplicationDbContext db, IEmailService emailService, IConfiguration config)
    {
        _db = db;
        _emailService = emailService;
        _appBaseUrl = (config["APP_BASE_URL"] ?? "http://localhost:4200").TrimEnd('/');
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

        var token = IssueToken(user);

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
            _db.Entry(token).State = EntityState.Detached;
            if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
            {
                return RegisterResult.Duplicate;
            }
            throw;
        }

        await _emailService.SendVerificationEmailAsync(user.Email, BuildVerificationLink(token.Token), ct);

        return RegisterResult.Ok(user);
    }

    public async Task<VerifyEmailResult> VerifyEmailAsync(string token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return VerifyEmailResult.InvalidOrExpired;
        }

        var record = await _db.VerificationTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == token, ct);

        if (record is null || record.IsUsed || record.ExpiresAt <= DateTime.UtcNow || record.User is null)
        {
            return VerifyEmailResult.InvalidOrExpired;
        }

        record.IsUsed = true;
        record.User.IsEmailVerified = true;
        await _db.SaveChangesAsync(ct);

        return VerifyEmailResult.Success;
    }

    public async Task ResendVerificationAsync(string email, CancellationToken ct = default)
    {
        var normalizedEmail = NormalizeEmail(email);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
        if (user is null || user.IsEmailVerified)
        {
            // No-op for unknown or already-verified emails — avoids user enumeration.
            return;
        }

        // Invalidate any outstanding unused tokens for this user.
        var outstanding = await _db.VerificationTokens
            .Where(t => t.UserId == user.Id && !t.IsUsed)
            .ToListAsync(ct);
        foreach (var t in outstanding)
        {
            t.IsUsed = true;
        }

        var token = IssueToken(user);
        await _db.SaveChangesAsync(ct);

        await _emailService.SendVerificationEmailAsync(user.Email, BuildVerificationLink(token.Token), ct);
    }

    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var normalizedEmail = NormalizeEmail(email);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        // Same response for unknown email and wrong password — no account enumeration.
        if (user is null || !Argon2.Verify(user.PasswordHash, password))
        {
            return LoginResult.InvalidCredentials;
        }

        if (!user.IsEmailVerified)
        {
            return LoginResult.Unverified;
        }

        return LoginResult.Ok(user);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    private VerificationToken IssueToken(User user)
    {
        var now = DateTime.UtcNow;
        var token = new VerificationToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = GenerateToken(),
            ExpiresAt = now.Add(TokenLifetime),
            IsUsed = false,
            CreatedAt = now,
        };
        _db.VerificationTokens.Add(token);
        return token;
    }

    private string BuildVerificationLink(string token) =>
        $"{_appBaseUrl}/verify-email?token={Uri.EscapeDataString(token)}";

    private static string GenerateToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
