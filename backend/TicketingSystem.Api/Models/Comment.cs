namespace TicketingSystem.Api.Models;

/// <summary>
/// An immutable comment on a ticket. Created once and never edited or deleted
/// directly — comments cascade-delete with their ticket.
/// </summary>
public class Comment
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid AuthorId { get; set; }
    public User? Author { get; set; }

    public required string Body { get; set; }

    public DateTime CreatedAt { get; set; }
}
