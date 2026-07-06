using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IAuthService, AuthService>();

var connectionString = builder.Configuration["BACKEND_DB_CONNECTION"]
    ?? throw new InvalidOperationException(
        "BACKEND_DB_CONNECTION is not configured. Set it via environment (see .env).");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Apply any pending EF Core migrations on startup so `docker compose up` is self-contained.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();
