using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Controllers;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.DTOs.Tickets;
using TicketingSystem.Api.Models;
using Xunit;

namespace TicketingSystem.Tests;

public class TicketsControllerTests
{
    private static ApplicationDbContext NewContext()
    {
        // Unique in-memory database per test so they don't share state.
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Create_WithEpicFromDifferentTeam_ReturnsBadRequest()
    {
        using var db = NewContext();
        var teamA = new Team { Id = Guid.NewGuid(), Name = "A", CreatedAt = DateTime.UtcNow };
        var teamB = new Team { Id = Guid.NewGuid(), Name = "B", CreatedAt = DateTime.UtcNow };
        var epicInA = new Epic { Id = Guid.NewGuid(), TeamId = teamA.Id, Name = "E", CreatedAt = DateTime.UtcNow };
        db.Teams.AddRange(teamA, teamB);
        db.Epics.Add(epicInA);
        await db.SaveChangesAsync();

        var controller = new TicketsController(db);

        // Ticket in team B but referencing an epic that belongs to team A.
        var request = new CreateTicketRequest
        {
            TeamId = teamB.Id,
            EpicId = epicInA.Id,
            Title = "Cross-team",
            Type = "Task",
        };

        var result = await controller.Create(request, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(db.Tickets); // nothing persisted
    }

    [Fact]
    public async Task Update_WithIdenticalValues_DoesNotAdvanceModifiedAt()
    {
        using var db = NewContext();
        var team = new Team { Id = Guid.NewGuid(), Name = "T", CreatedAt = DateTime.UtcNow };
        db.Teams.Add(team);
        var original = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TeamId = team.Id,
            EpicId = null,
            Title = "Same",
            Description = null,
            Type = TicketType.Task,
            State = TicketState.Backlog,
            CreatedAt = original,
            ModifiedAt = original,
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        var controller = new TicketsController(db);
        var request = new UpdateTicketRequest
        {
            TeamId = team.Id,
            EpicId = null,
            Title = "Same",
            Description = null,
            Type = "Task",
            State = "Backlog",
        };

        var result = await controller.Update(ticket.Id, request, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        var reloaded = await db.Tickets.FindAsync(ticket.Id);
        Assert.Equal(original, reloaded!.ModifiedAt); // unchanged — no real edit
    }

    [Fact]
    public async Task Update_WithChangedValue_AdvancesModifiedAt()
    {
        using var db = NewContext();
        var team = new Team { Id = Guid.NewGuid(), Name = "T", CreatedAt = DateTime.UtcNow };
        db.Teams.Add(team);
        var original = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TeamId = team.Id,
            Title = "Before",
            Type = TicketType.Task,
            State = TicketState.Backlog,
            CreatedAt = original,
            ModifiedAt = original,
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        var controller = new TicketsController(db);
        var request = new UpdateTicketRequest
        {
            TeamId = team.Id,
            EpicId = null,
            Title = "After", // changed
            Description = null,
            Type = "Task",
            State = "Backlog",
        };

        var result = await controller.Update(ticket.Id, request, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        var reloaded = await db.Tickets.FindAsync(ticket.Id);
        Assert.True(reloaded!.ModifiedAt > original); // advanced
        Assert.Equal("After", reloaded.Title);
    }
}
