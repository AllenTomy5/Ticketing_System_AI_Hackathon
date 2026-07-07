using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Comments;

public class CommentResponse
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorEmail { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static CommentResponse FromEntity(Comment c) => new()
    {
        Id = c.Id,
        TicketId = c.TicketId,
        AuthorId = c.AuthorId,
        AuthorEmail = c.Author?.Email ?? string.Empty,
        Body = c.Body,
        CreatedAt = c.CreatedAt,
    };
}
