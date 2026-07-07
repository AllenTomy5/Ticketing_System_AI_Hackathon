using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Teams;

public class TeamResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static TeamResponse FromEntity(Team team) => new()
    {
        Id = team.Id,
        Name = team.Name,
        CreatedAt = team.CreatedAt,
    };
}
