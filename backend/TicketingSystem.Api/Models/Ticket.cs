namespace TicketingSystem.Api.Models;

/// <summary>
/// A unit of work on the board. Belongs to a team, optionally to an epic
/// (which must belong to the same team). <see cref="ModifiedAt"/> only advances
/// when a PUT actually changes a field (see TicketsController).
/// </summary>
public class Ticket
{
    public Guid Id { get; set; }

    public Guid TeamId { get; set; }
    public Team? Team { get; set; }

    /// <summary>Optional epic. When set, the epic must belong to <see cref="TeamId"/>.</summary>
    public Guid? EpicId { get; set; }
    public Epic? Epic { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    public TicketType Type { get; set; }

    public TicketState State { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ModifiedAt { get; set; }
}
