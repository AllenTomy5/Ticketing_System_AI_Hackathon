using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Tickets;

public class UpdateTicketRequest
{
    [Required]
    public Guid TeamId { get; set; }

    public Guid? EpicId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    public string State { get; set; } = string.Empty;
}
