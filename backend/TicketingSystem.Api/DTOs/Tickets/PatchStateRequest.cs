using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Tickets;

public class PatchStateRequest
{
    /// <summary>One of: Backlog, Todo, InProgress, InReview, Done.</summary>
    [Required]
    public string State { get; set; } = string.Empty;
}
