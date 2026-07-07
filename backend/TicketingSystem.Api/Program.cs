using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.Options;
using TicketingSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// SMTP config from flat SMTP_* env vars (see .env). Empty username => no auth.
builder.Services.Configure<SmtpOptions>(opts =>
{
    var cfg = builder.Configuration;
    opts.Host = cfg["SMTP_HOST"] ?? opts.Host;
    opts.Port = int.TryParse(cfg["SMTP_PORT"], out var port) ? port : opts.Port;
    opts.From = cfg["SMTP_FROM"] ?? opts.From;
    opts.Username = cfg["SMTP_USERNAME"] ?? string.Empty;
    opts.Password = cfg["SMTP_PASSWORD"] ?? string.Empty;
    opts.UseSsl = bool.TryParse(cfg["SMTP_USE_SSL"], out var useSsl) && useSsl;
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();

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
