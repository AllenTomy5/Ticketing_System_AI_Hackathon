using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Epics;

public class EpicResponse
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static EpicResponse FromEntity(Epic epic) => new()
    {
        Id = epic.Id,
        TeamId = epic.TeamId,
        Name = epic.Name,
        CreatedAt = epic.CreatedAt,
    };
}
