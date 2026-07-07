using TicketingSystem.Api.DTOs.Comments;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.DTOs.Tickets;

/// <summary>Single-ticket view: all ticket fields plus its comments (M5.1).</summary>
public class TicketDetailResponse
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Guid? EpicId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public List<CommentResponse> Comments { get; set; } = new();

    public static TicketDetailResponse FromEntity(Ticket t, IEnumerable<Comment> comments) => new()
    {
        Id = t.Id,
        TeamId = t.TeamId,
        EpicId = t.EpicId,
        Title = t.Title,
        Description = t.Description,
        Type = t.Type.ToString(),
        State = t.State.ToString(),
        CreatedAt = t.CreatedAt,
        ModifiedAt = t.ModifiedAt,
        Comments = comments.Select(CommentResponse.FromEntity).ToList(),
    };
}
