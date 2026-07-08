namespace TicketingSystem.Api.Models;

/// <summary>
/// An epic groups tickets within a single team. Name is unique within its team.
/// Deletion is blocked (HTTP 409) while tickets reference it — see EpicsController.
/// </summary>
public class Epic
{
    public Guid Id { get; set; }

    public Guid TeamId { get; set; }
    public Team? Team { get; set; }

    /// <summary>Unique within the owning team. Trimmed.</summary>
    public required string Name { get; set; }

    /// <summary>Optional free-text description.</summary>
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
}
