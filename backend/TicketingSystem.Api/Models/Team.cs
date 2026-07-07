namespace TicketingSystem.Api.Models;

/// <summary>
/// A team that owns epics and tickets. Name is unique. Deletion is blocked
/// (HTTP 409) while epics or tickets reference it — see TeamsController.
/// </summary>
public class Team
{
    public Guid Id { get; set; }

    /// <summary>Unique, trimmed team name.</summary>
    public required string Name { get; set; }

    public DateTime CreatedAt { get; set; }
}
