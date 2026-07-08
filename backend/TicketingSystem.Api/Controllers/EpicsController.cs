using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.DTOs.Epics;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/teams/{teamId:guid}/epics")]
public class EpicsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public EpicsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EpicResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid teamId, CancellationToken ct)
    {
        if (!await TeamExists(teamId, ct))
        {
            return NotFound(new { message = "Team not found." });
        }

        var epics = await _db.Epics
            .Where(e => e.TeamId == teamId)
            .OrderBy(e => e.Name)
            .Select(e => new EpicResponse
            {
                Id = e.Id,
                TeamId = e.TeamId,
                Name = e.Name,
                Description = e.Description,
                CreatedAt = e.CreatedAt,
                TicketCount = _db.Tickets.Count(t => t.EpicId == e.Id),
            })
            .ToListAsync(ct);
        return Ok(epics);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EpicResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid teamId, Guid id, CancellationToken ct)
    {
        var epic = await _db.Epics.FirstOrDefaultAsync(e => e.Id == id && e.TeamId == teamId, ct);
        return epic is null ? NotFound() : Ok(EpicResponse.FromEntity(epic));
    }

    [HttpPost]
    [ProducesResponseType(typeof(EpicResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(Guid teamId, [FromBody] CreateEpicRequest request, CancellationToken ct)
    {
        if (!await TeamExists(teamId, ct))
        {
            return NotFound(new { message = "Team not found." });
        }

        var name = request.Name.Trim();

        if (await _db.Epics.AnyAsync(e => e.TeamId == teamId && e.Name == name, ct))
        {
            return Conflict(new { message = $"An epic named '{name}' already exists in this team." });
        }

        var epic = new Epic
        {
            Id = Guid.NewGuid(),
            TeamId = teamId,
            Name = name,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CreatedAt = DateTime.UtcNow,
        };
        _db.Epics.Add(epic);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            _db.Entry(epic).State = EntityState.Detached;
            if (await _db.Epics.AnyAsync(e => e.TeamId == teamId && e.Name == name, ct))
            {
                return Conflict(new { message = $"An epic named '{name}' already exists in this team." });
            }
            throw;
        }

        var response = EpicResponse.FromEntity(epic);
        return CreatedAtAction(nameof(GetById), new { teamId, id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EpicResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid teamId, Guid id, [FromBody] UpdateEpicRequest request, CancellationToken ct)
    {
        var epic = await _db.Epics.FirstOrDefaultAsync(e => e.Id == id && e.TeamId == teamId, ct);
        if (epic is null)
        {
            return NotFound();
        }

        var name = request.Name.Trim();

        if (await _db.Epics.AnyAsync(e => e.TeamId == teamId && e.Name == name && e.Id != id, ct))
        {
            return Conflict(new { message = $"An epic named '{name}' already exists in this team." });
        }

        epic.Name = name;
        epic.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        await _db.SaveChangesAsync(ct);

        return Ok(EpicResponse.FromEntity(epic));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid teamId, Guid id, CancellationToken ct)
    {
        var epic = await _db.Epics.FirstOrDefaultAsync(e => e.Id == id && e.TeamId == teamId, ct);
        if (epic is null)
        {
            return NotFound();
        }

        // Block deletion while tickets reference this epic.
        if (await _db.Tickets.AnyAsync(t => t.EpicId == id, ct))
        {
            return Conflict(new { message = "Epic has tickets and cannot be deleted." });
        }

        _db.Epics.Remove(epic);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    private Task<bool> TeamExists(Guid teamId, CancellationToken ct) =>
        _db.Teams.AnyAsync(t => t.Id == teamId, ct);
}
