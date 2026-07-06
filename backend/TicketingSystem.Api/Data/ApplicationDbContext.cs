using Microsoft.EntityFrameworkCore;

namespace TicketingSystem.Api.Data;

/// <summary>
/// EF Core database context for the ticketing system.
/// Entity DbSets are added incrementally as models are introduced (M1.1 onward).
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets are added per-module as entities are created:
    //   M1.1 Users, M1.2 VerificationTokens, M2.1 Teams, M3.1 Epics, M4.1 Tickets, M5.1 Comments
}
