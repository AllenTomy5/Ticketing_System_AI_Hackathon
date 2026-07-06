using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Auth;

/// <summary>Public representation of a user. Never exposes the password hash.</summary>
public class UserResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; }
    public DateTime CreatedAt { get; set; }

    public static UserResponse FromEntity(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        IsEmailVerified = user.IsEmailVerified,
        CreatedAt = user.CreatedAt,
    };
}
