using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketingSystem.Api.Data;

/// <summary>
/// Used only by the EF Core CLI tools (e.g. `dotnet ef migrations add`) at design time.
/// Migrations are model-only operations that do not connect to the database, so the
/// connection string here just needs to be well-formed. Falls back to a localhost
/// placeholder when BACKEND_DB_CONNECTION is not set in the shell.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("BACKEND_DB_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=ticketing;Username=ticketing_user;Password=changeme";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
