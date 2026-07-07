namespace TicketingSystem.Api.Models;

/// <summary>
/// The 5-state Kanban workflow. Order reflects the intended progression:
/// Backlog → Todo → InProgress → InReview → Done. Stored as a string in the DB.
/// </summary>
public enum TicketState
{
    Backlog,
    Todo,
    InProgress,
    InReview,
    Done,
}
