using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.DTOs.Tickets;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TicketsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? teamId,
        [FromQuery] Guid? epicId,
        [FromQuery] string? state,
        [FromQuery] string? type,
        CancellationToken ct)
    {
        var query = _db.Tickets.AsQueryable();

        if (teamId is not null) query = query.Where(t => t.TeamId == teamId);
        if (epicId is not null) query = query.Where(t => t.EpicId == epicId);

        if (!string.IsNullOrWhiteSpace(state))
        {
            if (!TryParseEnum<TicketState>(state, out var s))
            {
                return BadRequest(new { message = $"Invalid state '{state}'." });
            }
            query = query.Where(t => t.State == s);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            if (!TryParseEnum<TicketType>(type, out var ty))
            {
                return BadRequest(new { message = $"Invalid type '{type}'." });
            }
            query = query.Where(t => t.Type == ty);
        }

        var tickets = await query
            .OrderByDescending(t => t.ModifiedAt)
            .Select(t => TicketResponse.FromEntity(t))
            .ToListAsync(ct);
        return Ok(tickets);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null)
        {
            return NotFound();
        }

        var comments = await _db.Comments
            .Include(c => c.Author)
            .Where(c => c.TicketId == id)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);

        return Ok(TicketDetailResponse.FromEntity(ticket, comments));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request, CancellationToken ct)
    {
        if (!TryParseEnum<TicketType>(request.Type, out var type))
        {
            return BadRequest(new { message = $"Invalid type '{request.Type}'." });
        }

        var state = TicketState.Backlog;
        if (!string.IsNullOrWhiteSpace(request.State) && !TryParseEnum(request.State, out state))
        {
            return BadRequest(new { message = $"Invalid state '{request.State}'." });
        }

        var referenceError = await ValidateTeamAndEpic(request.TeamId, request.EpicId, ct);
        if (referenceError is not null)
        {
            return BadRequest(new { message = referenceError });
        }

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TeamId = request.TeamId,
            EpicId = request.EpicId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Type = type,
            State = state,
            CreatedAt = now,
            ModifiedAt = now,
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);

        var response = TicketResponse.FromEntity(ticket);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTicketRequest request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!TryParseEnum<TicketType>(request.Type, out var type))
        {
            return BadRequest(new { message = $"Invalid type '{request.Type}'." });
        }
        if (!TryParseEnum<TicketState>(request.State, out var state))
        {
            return BadRequest(new { message = $"Invalid state '{request.State}'." });
        }

        var referenceError = await ValidateTeamAndEpic(request.TeamId, request.EpicId, ct);
        if (referenceError is not null)
        {
            return BadRequest(new { message = referenceError });
        }

        var title = request.Title.Trim();

        // Field-by-field compare: only advance ModifiedAt if something actually changed.
        var changed =
            ticket.TeamId != request.TeamId ||
            ticket.EpicId != request.EpicId ||
            ticket.Title != title ||
            ticket.Description != request.Description ||
            ticket.Type != type ||
            ticket.State != state;

        if (changed)
        {
            ticket.TeamId = request.TeamId;
            ticket.EpicId = request.EpicId;
            ticket.Title = title;
            ticket.Description = request.Description;
            ticket.Type = type;
            ticket.State = state;
            ticket.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }

        return Ok(TicketResponse.FromEntity(ticket));
    }

    /// <summary>
    /// Fast state-only update used by the Kanban board's drag-and-drop.
    /// No-op (does not advance ModifiedAt) when the state is unchanged.
    /// </summary>
    [HttpPatch("{id:guid}/state")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PatchState(Guid id, [FromBody] PatchStateRequest request, CancellationToken ct)
    {
        if (!TryParseEnum<TicketState>(request.State, out var state))
        {
            return BadRequest(new { message = $"Invalid state '{request.State}'." });
        }

        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null)
        {
            return NotFound();
        }

        if (ticket.State != state)
        {
            ticket.State = state;
            ticket.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }

        return Ok(TicketResponse.FromEntity(ticket));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null)
        {
            return NotFound();
        }

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>
    /// Returns an error message if the team doesn't exist, or the epic doesn't exist,
    /// or the epic belongs to a different team. Null means valid.
    /// </summary>
    private async Task<string?> ValidateTeamAndEpic(Guid teamId, Guid? epicId, CancellationToken ct)
    {
        if (!await _db.Teams.AnyAsync(t => t.Id == teamId, ct))
        {
            return "Team not found.";
        }

        if (epicId is not null)
        {
            var epic = await _db.Epics.FirstOrDefaultAsync(e => e.Id == epicId, ct);
            if (epic is null)
            {
                return "Epic not found.";
            }
            if (epic.TeamId != teamId)
            {
                return "Epic must belong to the same team as the ticket.";
            }
        }

        return null;
    }

    private static bool TryParseEnum<TEnum>(string value, out TEnum result) where TEnum : struct =>
        Enum.TryParse(value, ignoreCase: true, out result) && Enum.IsDefined(typeof(TEnum), result);
}
