using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Auth;

public class ResendVerificationRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(320)]
    public string Email { get; set; } = string.Empty;
}
