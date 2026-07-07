using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Teams;

public class UpdateTeamRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
