using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Epics;

public class CreateEpicRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}
