using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Teams;

public class TeamResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>Populated by the list endpoint; 0 on single-item responses.</summary>
    public int TicketCount { get; set; }
    public int EpicCount { get; set; }

    public static TeamResponse FromEntity(Team team) => new()
    {
        Id = team.Id,
        Name = team.Name,
        CreatedAt = team.CreatedAt,
    };
}
