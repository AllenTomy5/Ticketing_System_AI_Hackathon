using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Api.Data;
using TicketingSystem.Api.Options;
using TicketingSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Cookie-based session auth (HttpOnly, SameSite=Lax). No JWT.
// For API calls, return 401/403 status codes instead of redirecting to a login page.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "ts_session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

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
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();
