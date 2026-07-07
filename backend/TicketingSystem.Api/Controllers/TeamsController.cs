using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.DTOs.Teams;
using TicketingSystem.Api.Models;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/teams")]
public class TeamsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TeamsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TeamResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var teams = await _db.Teams
            .OrderBy(t => t.Name)
            .Select(t => TeamResponse.FromEntity(t))
            .ToListAsync(ct);
        return Ok(teams);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TeamResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var team = await _db.Teams.FindAsync(new object[] { id }, ct);
        return team is null ? NotFound() : Ok(TeamResponse.FromEntity(team));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TeamResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateTeamRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();

        if (await _db.Teams.AnyAsync(t => t.Name == name, ct))
        {
            return Conflict(new { message = $"A team named '{name}' already exists." });
        }

        var team = new Team { Id = Guid.NewGuid(), Name = name, CreatedAt = DateTime.UtcNow };
        _db.Teams.Add(team);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Concurrent insert of the same name hit the unique index.
            _db.Entry(team).State = EntityState.Detached;
            if (await _db.Teams.AnyAsync(t => t.Name == name, ct))
            {
                return Conflict(new { message = $"A team named '{name}' already exists." });
            }
            throw;
        }

        var response = TeamResponse.FromEntity(team);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TeamResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTeamRequest request, CancellationToken ct)
    {
        var team = await _db.Teams.FindAsync(new object[] { id }, ct);
        if (team is null)
        {
            return NotFound();
        }

        var name = request.Name.Trim();

        if (await _db.Teams.AnyAsync(t => t.Name == name && t.Id != id, ct))
        {
            return Conflict(new { message = $"A team named '{name}' already exists." });
        }

        team.Name = name;
        await _db.SaveChangesAsync(ct);

        return Ok(TeamResponse.FromEntity(team));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var team = await _db.Teams.FindAsync(new object[] { id }, ct);
        if (team is null)
        {
            return NotFound();
        }

        // TODO (M3.1 / M4.1): block deletion with 409 when epics or tickets
        // reference this team. Those tables do not exist yet, so there is
        // nothing to guard against here. Wire this up when Epics/Tickets land:
        //   if (await _db.Epics.AnyAsync(e => e.TeamId == id, ct) ||
        //       await _db.Tickets.AnyAsync(t => t.TeamId == id, ct))
        //       return Conflict(new { message = "Team has epics or tickets and cannot be deleted." });

        _db.Teams.Remove(team);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
