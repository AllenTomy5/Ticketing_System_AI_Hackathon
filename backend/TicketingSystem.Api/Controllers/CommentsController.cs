using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.DTOs.Comments;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets/{ticketId:guid}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CommentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CommentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid ticketId, CancellationToken ct)
    {
        if (!await _db.Tickets.AnyAsync(t => t.Id == ticketId, ct))
        {
            return NotFound(new { message = "Ticket not found." });
        }

        var comments = await _db.Comments
            .Include(c => c.Author)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => CommentResponse.FromEntity(c))
            .ToListAsync(ct);

        return Ok(comments);
    }

    /// <summary>
    /// Adds an immutable comment authored by the current user. Deliberately does NOT
    /// touch the ticket entity, so the ticket's ModifiedAt is left unchanged.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CommentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid ticketId, [FromBody] CreateCommentRequest request, CancellationToken ct)
    {
        if (!await _db.Tickets.AnyAsync(t => t.Id == ticketId, ct))
        {
            return NotFound(new { message = "Ticket not found." });
        }

        var authorId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var authorEmail = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            AuthorId = authorId,
            Body = request.Body.Trim(),
            CreatedAt = DateTime.UtcNow,
        };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync(ct);

        var response = new CommentResponse
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            AuthorId = comment.AuthorId,
            AuthorEmail = authorEmail,
            Body = comment.Body,
            CreatedAt = comment.CreatedAt,
        };
        return CreatedAtAction(nameof(GetAll), new { ticketId }, response);
    }
}
