using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Tickets;

public class CreateTicketRequest
{
    [Required]
    public Guid TeamId { get; set; }

    /// <summary>Optional. When set, the epic must belong to <see cref="TeamId"/>.</summary>
    public Guid? EpicId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    /// <summary>One of: Bug, Task, Story.</summary>
    [Required]
    public string Type { get; set; } = string.Empty;

    /// <summary>Optional. One of: Backlog, Todo, InProgress, InReview, Done. Defaults to Backlog.</summary>
    public string? State { get; set; }
}
