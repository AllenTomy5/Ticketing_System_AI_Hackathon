using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Api.DTOs.Comments;

public class CreateCommentRequest
{
    [Required]
    [MaxLength(4000)]
    public string Body { get; set; } = string.Empty;
}
