using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Epics;

public class EpicResponse
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>Populated by the list endpoint; 0 on single-item responses.</summary>
    public int TicketCount { get; set; }

    public static EpicResponse FromEntity(Epic epic) => new()
    {
        Id = epic.Id,
        TeamId = epic.TeamId,
        Name = epic.Name,
        Description = epic.Description,
        CreatedAt = epic.CreatedAt,
    };
}
