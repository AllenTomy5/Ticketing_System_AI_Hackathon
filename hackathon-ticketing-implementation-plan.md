# Hackathon Ticketing System — Full Implementation Plan

## Architecture & Key Decisions

| Concern | Decision |
|---|---|
| Frontend | Angular (standalone container, port 4200) |
| Backend | .NET 8 Web API (standalone container, port 5000) |
| Database | PostgreSQL 16 |
| Auth | Cookie-based sessions (HttpOnly, SameSite=Lax) |
| CORS | Explicitly configured on .NET to allow Angular origin |
| SMTP (dev) | Mailhog (Docker, web UI on port 8025) |
| SMTP (prod) | Switchable via environment variables |
| Migrations | EF Core Migrations (auto-applied on startup) |
| Password hashing | Argon2id via `Isopoh.Cryptography.Argon2` |
| ORM | Entity Framework Core |
| Drag and drop | Angular CDK DragDrop |

---

## How to Use This Plan

1. Read the `agent.md` section below — this is a living file you maintain in your repo root.
2. At the start of each Claude Code session, open `agent.md` and copy its current content.
3. Paste it at the top of your Claude Code prompt, followed by the phase prompt from this document.
4. After Claude Code completes a sub-phase, apply the `agent.md` update listed at the end of that sub-phase.
5. Commit the updated `agent.md` along with the code changes.

> **Rule:** Never skip the `agent.md` update. It is the only thing that prevents Claude Code from re-reading the entire codebase every session.

---

## agent.md — Initial Template

Create this file at the repo root before starting Phase 1. Claude Code will update it as work progresses.

```markdown
# agent.md — Ticketing System Codebase Status

## Project Overview
Kanban-style ticket tracker. Angular frontend, .NET 8 backend, PostgreSQL database, all in Docker Compose.

## Architecture
- Frontend: Angular @ localhost:4200
- Backend: .NET 8 Web API @ localhost:5000
- Database: PostgreSQL 16
- SMTP (dev): Mailhog @ localhost:8025 (web UI)
- Auth: Cookie-based sessions (HttpOnly, SameSite=Lax)
- CORS: Configured on backend to allow http://localhost:4200
- Migrations: EF Core, auto-applied on startup
- Password hashing: Argon2id

## Repo Structure
(updated as files are added)

## Environment Variables
(updated as variables are introduced)

## Database Schema
(updated as entities are added)

## Implemented Endpoints
(updated after each phase)

## Implemented Screens
(updated after each phase)

## Current Status
Phase 0 — Not started

## What Was Last Done
Nothing yet.

## What Is Next
Phase 1.1 — Project skeleton and Docker Compose setup
```

---

## Phase 1 — Project Skeleton

### Phase 1.1 — Repo Structure, Docker Compose, and Service Scaffolding

**Goal:** A working `docker compose up --build` that starts all four containers (Angular dev server, .NET API, PostgreSQL, Mailhog). No application logic yet — just confirmed connectivity between services.

**Expected outputs:**
- `/docker-compose.yml`
- `/backend/` — .NET 8 Web API project
- `/frontend/` — Angular project (scaffolded)
- `/backend/Dockerfile`
- `/frontend/Dockerfile`
- `/.env.example`
- `/backend/appsettings.Development.json` (no secrets committed)

---

**Claude Code Prompt 1.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 1.1 — Project Skeleton and Docker Compose

Create the full project scaffold with the following structure:

```
/
├── docker-compose.yml
├── .env.example
├── .gitignore
├── README.md (placeholder, will be completed later)
├── backend/
│   ├── Dockerfile
│   ├── TicketingSystem.sln
│   └── TicketingSystem.Api/
│       ├── TicketingSystem.Api.csproj
│       ├── Program.cs
│       └── appsettings.json
└── frontend/
    ├── Dockerfile
    └── (Angular project scaffolded with `ng new`)
```

### docker-compose.yml requirements:
- Service: `db` — postgres:16-alpine, port 5432, volume for persistence, env vars for DB name/user/password read from .env
- Service: `mailhog` — mailhog/mailhog, ports 1025 (SMTP) and 8025 (web UI)
- Service: `backend` — built from ./backend/Dockerfile, port 5000, depends_on db and mailhog, environment variables for DB connection string and SMTP from .env
- Service: `frontend` — built from ./frontend/Dockerfile, port 4200, depends_on backend

### .env.example content:
```
POSTGRES_DB=ticketing
POSTGRES_USER=ticketing_user
POSTGRES_PASSWORD=changeme

BACKEND_DB_CONNECTION=Host=db;Port=5432;Database=ticketing;Username=ticketing_user;Password=changeme

SMTP_HOST=mailhog
SMTP_PORT=1025
SMTP_FROM=noreply@ticketing.local
SMTP_USERNAME=
SMTP_PASSWORD=
SMTP_USE_SSL=false

COOKIE_DOMAIN=localhost
APP_BASE_URL=http://localhost:4200
```

### Backend (Program.cs) requirements:
- .NET 8 minimal API or controller-based (use controllers for clarity)
- Add CORS policy named "AllowAngular" allowing origin http://localhost:4200, all headers, all methods, and credentials (required for cookies)
- Add a GET /health endpoint returning 200 OK with body "healthy"
- Read all config from environment variables / appsettings
- No hardcoded secrets anywhere

### Backend Dockerfile:
- Multi-stage: build stage uses mcr.microsoft.com/dotnet/sdk:8.0, runtime stage uses mcr.microsoft.com/dotnet/aspnet:8.0
- Expose port 5000
- Set ASPNETCORE_URLS=http://+:5000

### Frontend (Angular):
- Scaffold with `ng new frontend --routing --style=scss --skip-git`
- Add Angular CDK: `ng add @angular/cdk`
- Add Angular Material: `ng add @angular/material`
- Dockerfile uses node:20-alpine, runs `ng serve --host 0.0.0.0 --port 4200 --disable-host-check`
- In angular.json or environment files, set the API base URL to http://localhost:5000

### .gitignore must include:
- .env (not .env.example)
- node_modules
- bin/, obj/
- *.user

After scaffolding, verify that `docker compose up --build` starts all containers without errors. The health endpoint GET http://localhost:5000/health must return 200.

Do not implement any application logic yet.
```

---

**agent.md update after 1.1:**

Update the following sections:

```markdown
## Repo Structure
/
├── docker-compose.yml
├── .env.example
├── .gitignore
├── README.md
├── backend/
│   ├── Dockerfile
│   ├── TicketingSystem.sln
│   └── TicketingSystem.Api/
│       ├── TicketingSystem.Api.csproj
│       ├── Program.cs
│       └── appsettings.json
└── frontend/
    ├── Dockerfile
    └── [Angular project files]

## Environment Variables
POSTGRES_DB, POSTGRES_USER, POSTGRES_PASSWORD — database credentials
BACKEND_DB_CONNECTION — full EF Core connection string
SMTP_HOST, SMTP_PORT, SMTP_FROM, SMTP_USERNAME, SMTP_PASSWORD, SMTP_USE_SSL — mailer config
COOKIE_DOMAIN — used for cookie scoping
APP_BASE_URL — frontend base URL, used in verification email links

## Implemented Endpoints
GET /health → 200 "healthy"

## Current Status
Phase 1.1 complete — All containers start. Health endpoint confirmed.

## What Was Last Done
Phase 1.1: Docker Compose scaffold with backend, frontend, db, mailhog. CORS configured. Health endpoint working.

## What Is Next
Phase 1.2 — EF Core setup, database connection, migrations infrastructure
```

---

### Phase 1.2 — EF Core Setup and Migrations Infrastructure

**Goal:** EF Core connected to PostgreSQL. DbContext created. Migrations infrastructure in place. On startup, pending migrations are auto-applied. A clean database results in schema-only (no seed data).

**Expected outputs:**
- `ApplicationDbContext.cs`
- Initial migration file
- Updated `Program.cs` with migration auto-apply on startup
- NuGet packages added: `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`

---

**Claude Code Prompt 1.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 1.2 — EF Core Setup and Migrations Infrastructure

### Steps:

1. Add NuGet packages to TicketingSystem.Api.csproj:
   - Npgsql.EntityFrameworkCore.PostgreSQL
   - Microsoft.EntityFrameworkCore.Design
   - Microsoft.EntityFrameworkCore.Tools

2. Create folder structure inside TicketingSystem.Api/:
   - /Data/ApplicationDbContext.cs
   - /Models/ (empty for now, will add entities in later phases)

3. ApplicationDbContext.cs:
   - Extend DbContext
   - Constructor takes DbContextOptions<ApplicationDbContext>
   - No DbSets yet — they will be added per phase
   - Override OnModelCreating for future use

4. Register in Program.cs:
   - Read connection string from environment variable BACKEND_DB_CONNECTION
   - Register ApplicationDbContext with UseNpgsql
   - Add a startup block that calls context.Database.MigrateAsync() on app start — this auto-applies pending migrations

5. Create the initial migration:
   - Run: dotnet ef migrations add InitialCreate --project TicketingSystem.Api
   - This creates an empty migration (no tables yet — entities come in Phase 2+)

6. Verify:
   - docker compose up --build should start without errors
   - Migrations table (EF's __EFMigrationsHistory) should be created in PostgreSQL on startup
   - No application tables yet, no seed data

Do not add any entity models yet. Keep the DbContext empty.
```

---

**agent.md update after 1.2:**

```markdown
## Repo Structure
(add to backend)
└── TicketingSystem.Api/
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Models/  (empty)
    ├── Migrations/
    │   └── [InitialCreate migration files]

## Database Schema
__EFMigrationsHistory — EF Core migration tracking table (auto-created)
No application tables yet.

## Current Status
Phase 1.2 complete — EF Core connected to PostgreSQL. Auto-migration on startup confirmed.

## What Was Last Done
Phase 1.2: EF Core + Npgsql wired up. ApplicationDbContext created. InitialCreate migration applied on startup.

## What Is Next
Phase 2.1 — User entity, registration endpoint, Argon2id password hashing
```

---

## Phase 2 — Authentication

### Phase 2.1 — User Entity, Registration, and Password Hashing

**Goal:** Users can register with email + password. Password is hashed with Argon2id. Email is stored normalized (lowercase, trimmed). Duplicate email returns 409. No login yet.

**Expected outputs:**
- `Models/User.cs`
- `Models/EmailVerificationToken.cs`
- Migration for users and verification tokens tables
- `Controllers/AuthController.cs` with POST /api/auth/register
- `Services/PasswordHasher.cs`
- DTOs for registration request/response

---

**Claude Code Prompt 2.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 2.1 — User Entity, Registration, and Password Hashing

### 1. Add NuGet package:
- Isopoh.Cryptography.Argon2 (for Argon2id password hashing)

### 2. Create Models/User.cs:
```csharp
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;        // stored lowercase, trimmed
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    public ICollection<EmailVerificationToken> VerificationTokens { get; set; } = new List<EmailVerificationToken>();
}
```

### 3. Create Models/EmailVerificationToken.cs:
```csharp
public class EmailVerificationToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;   // stored as a secure random string
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; }
}
```

### 4. Update ApplicationDbContext:
- Add DbSet<User> Users
- Add DbSet<EmailVerificationToken> VerificationTokens
- In OnModelCreating:
  - User.Email has a unique index
  - EmailVerificationToken.Token has a unique index
  - EmailVerificationToken has FK to User with cascade delete

### 5. Create migration:
- dotnet ef migrations add AddUsersAndTokens

### 6. Create Services/PasswordHasher.cs:
- Method: string Hash(string plainPassword) — uses Argon2id
- Method: bool Verify(string plainPassword, string hash) — verifies against stored hash
- Register as singleton in Program.cs

### 7. Create DTOs/Auth/RegisterRequest.cs:
```csharp
public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

### 8. Create Controllers/AuthController.cs with POST /api/auth/register:
- Validate: email not empty, valid email format, password >= 8 chars
- Normalize email: trim and lowercase
- Check if email already exists → return 409 Conflict with message "Email already registered"
- Hash password with PasswordHasher
- Create User with IsEmailVerified = false, CreatedAt = DateTime.UtcNow
- Save to database
- Return 201 Created with body: { "message": "Registration successful. Please check your email to verify your account." }
- Do NOT send verification email yet (that is Phase 2.2)
- Do NOT log in the user automatically

### 9. Protect nothing yet — auth middleware comes in Phase 2.3.
```

---

**agent.md update after 2.1:**

```markdown
## Database Schema
__EFMigrationsHistory
Users (Id UUID PK, Email VARCHAR UNIQUE, PasswordHash TEXT, IsEmailVerified BOOL, CreatedAt TIMESTAMPTZ)
EmailVerificationTokens (Id UUID PK, UserId UUID FK→Users, Token TEXT UNIQUE, ExpiresAt TIMESTAMPTZ, IsUsed BOOL, CreatedAt TIMESTAMPTZ)

## Implemented Endpoints
GET /health → 200
POST /api/auth/register → 201 on success, 409 if email taken, 400 on validation failure

## Current Status
Phase 2.1 complete — User registration working with Argon2id hashing.

## What Was Last Done
Phase 2.1: User + EmailVerificationToken entities, migration, PasswordHasher service, POST /api/auth/register.

## What Is Next
Phase 2.2 — Email verification: token generation, SMTP via Mailhog, verification endpoint
```

---

### Phase 2.2 — Email Verification Flow

**Goal:** On registration, a verification email is sent via Mailhog containing a link with a token. GET /api/auth/verify?token=... validates and marks the user verified. Tokens expire in 24h and are single-use. Resend endpoint invalidates old tokens and sends a new one.

**Expected outputs:**
- `Services/EmailService.cs`
- `Services/TokenService.cs`
- Additional endpoints on AuthController: GET /api/auth/verify, POST /api/auth/resend-verification

---

**Claude Code Prompt 2.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 2.2 — Email Verification Flow

### 1. Add NuGet package:
- MailKit (for SMTP email sending)

### 2. Create Services/TokenService.cs:
- Method: string GenerateSecureToken() — returns a cryptographically random URL-safe string (use RandomNumberGenerator, base64url encode 32 bytes)
- Register as singleton

### 3. Create Services/EmailService.cs:
- Read SMTP config from IConfiguration: SmtpHost, SmtpPort, SmtpFrom, SmtpUsername, SmtpPassword, SmtpUseSsl
- Map from environment variables (SMTP_HOST, SMTP_PORT, SMTP_FROM, SMTP_USERNAME, SMTP_PASSWORD, SMTP_USE_SSL)
- Method: Task SendVerificationEmailAsync(string toEmail, string verificationUrl)
  - Sends a plain-text email with subject "Verify your email"
  - Body includes the verificationUrl as a clickable link
  - Use MailKit's SmtpClient
  - If SmtpUsername is empty, connect without authentication (Mailhog case)
- Register as scoped

### 4. Update POST /api/auth/register to send verification email:
After saving the user:
- Generate a token using TokenService
- Create EmailVerificationToken: Token = generated token, ExpiresAt = UtcNow + 24h, IsUsed = false
- Save token to database
- Build verification URL: {APP_BASE_URL}/verify-email?token={token}
  - APP_BASE_URL read from config/env
- Call EmailService.SendVerificationEmailAsync
- If email sending fails, log the error but still return 201 (don't block registration)

### 5. Add GET /api/auth/verify?token=... to AuthController:
- Find token in EmailVerificationTokens where Token = param and IsUsed = false
- If not found → return 400 with { "error": "Invalid or already used token" }
- If found but ExpiresAt < UtcNow → return 400 with { "error": "Verification link has expired. Please request a new one." }
- If valid: mark token IsUsed = true, mark user IsEmailVerified = true, save
- Return 200 with { "message": "Email verified successfully. You can now log in." }

### 6. Add POST /api/auth/resend-verification to AuthController:
- Request body: { "email": "..." }
- Find user by normalized email
- If not found or already verified → return 200 with generic message (don't leak existence)
- Mark all existing unused tokens for this user as IsUsed = true (invalidate old tokens)
- Generate new token, create new EmailVerificationToken (ExpiresAt = UtcNow + 24h)
- Send verification email
- Return 200 with { "message": "If your email is registered and unverified, a new verification link has been sent." }

### 7. appsettings.json additions:
Add SMTP config section that reads from environment variables.
Add AppBaseUrl config key mapped from APP_BASE_URL env var.

Do not add any auth guards yet — that is Phase 2.3.
```

---

**agent.md update after 2.2:**

```markdown
## Implemented Endpoints
GET /health → 200
POST /api/auth/register → 201, sends verification email via Mailhog
GET /api/auth/verify?token= → 200 on success, 400 on invalid/expired
POST /api/auth/resend-verification → 200 (generic response to avoid leaking)

## Current Status
Phase 2.2 complete — Email verification flow working. Mailhog receives emails at localhost:8025.

## What Was Last Done
Phase 2.2: TokenService, EmailService (MailKit+Mailhog), verification email on register, verify endpoint, resend endpoint.

## What Is Next
Phase 2.3 — Login, logout, cookie session, and auth middleware
```

---

### Phase 2.3 — Login, Logout, Cookie Sessions, and Auth Middleware

**Goal:** Users can log in with email + password and receive an HttpOnly cookie session. All non-public endpoints require authentication. Unverified users cannot log in. Logout clears the cookie.

**Expected outputs:**
- Login and logout endpoints on AuthController
- Session/cookie configuration in Program.cs
- Auth middleware or policy that protects all API routes except the public ones
- `GET /api/auth/me` endpoint for the frontend to check session status

---

**Claude Code Prompt 2.3:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 2.3 — Login, Logout, Cookie Sessions, and Auth Middleware

### 1. Add NuGet packages:
- Microsoft.AspNetCore.Authentication.Cookies (if not already included in .NET 8)

### 2. Configure cookie authentication in Program.cs:
```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = "ticketing_session";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        // Return 401 JSON instead of redirect (SPA-friendly)
        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = 401;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = 403;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
```

Add app.UseAuthentication() and app.UseAuthorization() in the middleware pipeline, in that order, after app.UseCors().

### 3. Add POST /api/auth/login to AuthController:
Request body: { "email": "...", "password": "..." }
- Normalize email (trim, lowercase)
- Find user by email
- If not found → return 401 with { "error": "Invalid credentials" }
- Verify password with PasswordHasher.Verify
- If wrong password → return 401 with { "error": "Invalid credentials" }
- If user.IsEmailVerified == false → return 403 with { "error": "Please verify your email before logging in." }
- Create ClaimsPrincipal with claims: NameIdentifier = user.Id.ToString(), Email = user.Email
- Call HttpContext.SignInAsync with the claims principal
- Return 200 with { "id": user.Id, "email": user.Email }

### 4. Add POST /api/auth/logout to AuthController:
- Call HttpContext.SignOutAsync()
- Return 200 with { "message": "Logged out" }
- Mark this endpoint [AllowAnonymous] so it doesn't fail if already logged out

### 5. Add GET /api/auth/me to AuthController:
- Requires [Authorize]
- Returns { "id": ..., "email": ... } from claims
- Frontend uses this on startup to check if session is valid

### 6. Apply [Authorize] globally:
- Add a global authorization policy so all controllers require authentication by default
- Explicitly add [AllowAnonymous] to: POST /register, POST /login, GET /verify, POST /resend-verification, GET /health

### 7. CORS update:
Ensure AllowCredentials() is included in the CORS policy (required for cookies to be sent cross-origin).
Confirm the frontend origin http://localhost:4200 is explicitly listed (wildcard does not work with credentials).

### 8. Test:
- Register → verify email in Mailhog → login → GET /me returns user
- Hitting a protected endpoint without a session returns 401 JSON
- Logout then GET /me returns 401
```

---

**agent.md update after 2.3:**

```markdown
## Implemented Endpoints
GET /health → 200 (public)
POST /api/auth/register → 201 (public)
GET /api/auth/verify?token= → 200/400 (public)
POST /api/auth/resend-verification → 200 (public)
POST /api/auth/login → 200 with cookie, 401/403 (public)
POST /api/auth/logout → 200, clears cookie (public)
GET /api/auth/me → 200 with user info (protected)

## Current Status
Phase 2.3 complete — Full auth flow working. Cookie sessions active. All non-public endpoints require auth.

## What Was Last Done
Phase 2.3: Cookie auth configured, login/logout endpoints, [Authorize] applied globally, /me endpoint.

## What Is Next
Phase 2.4 — Angular auth screens: sign-up, login, verify email, resend verification
```

---

### Phase 2.4 — Angular Auth Screens

**Goal:** Angular has sign-up, login, email verification result, and resend verification screens. Auth state is tracked in a service. Unauthenticated users are redirected to login. Authenticated users are redirected away from auth screens.

**Expected outputs:**
- `AuthService` (Angular) with login, logout, register, checkSession methods
- `AuthGuard` — redirects to login if not authenticated
- `GuestGuard` — redirects to home if already authenticated
- Sign-up component
- Login component
- Verify email result component
- Resend verification component
- Routing configured

---

**Claude Code Prompt 2.4:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 2.4 — Angular Auth Screens

Use Angular standalone components. Use Angular Material for UI components throughout. Use Angular's HttpClient with withCredentials: true on all requests (required for cookies).

### 1. Create src/app/core/services/auth.service.ts:
- Property: currentUser$ — BehaviorSubject<{id: string, email: string} | null>
- Method: checkSession() — calls GET /api/auth/me, sets currentUser$ on success, null on 401
- Method: login(email, password) — POST /api/auth/login, sets currentUser$ on success
- Method: logout() — POST /api/auth/logout, sets currentUser$ to null
- Method: register(email, password) — POST /api/auth/register
- Method: resendVerification(email) — POST /api/auth/resend-verification
- Call checkSession() once on app startup (in AppComponent ngOnInit or APP_INITIALIZER)

### 2. Create src/app/core/guards/auth.guard.ts:
- If currentUser$ is null → redirect to /login
- Use the inject() pattern (functional guard)

### 3. Create src/app/core/guards/guest.guard.ts:
- If currentUser$ is not null → redirect to /board
- Use the inject() pattern (functional guard)

### 4. Create src/app/core/interceptors/http-error.interceptor.ts:
- Intercept 401 responses globally → navigate to /login
- Intercept 403 responses → show a snackbar "Access denied"
- Do not intercept 401 from /api/auth/me (that is the session check)

### 5. Create auth components (each standalone, using Angular Material):

**LoginComponent (/login):**
- Email and password fields (mat-form-field)
- Login button
- Link to /signup
- On success → navigate to /board
- On 401 → show error "Invalid email or password"
- On 403 → show error "Please verify your email before logging in." with a "Resend verification" link

**SignUpComponent (/signup):**
- Email and password fields
- On success → show message "Registration successful! Check your email to verify your account."
- On 409 → show error "This email is already registered."
- Do not auto-navigate after sign-up

**VerifyEmailComponent (/verify-email):**
- On load, read ?token= from query params
- Call GET /api/auth/verify?token=...
- Show success: "Email verified! You can now log in." with a link to /login
- Show error: display the error message from backend + link to /resend-verification

**ResendVerificationComponent (/resend-verification):**
- Email input field
- Button to resend
- Show: "If your account exists and is unverified, a new link has been sent."

### 6. Configure app routing:
```
/login → LoginComponent (GuestGuard)
/signup → SignUpComponent (GuestGuard)
/verify-email → VerifyEmailComponent (no guard)
/resend-verification → ResendVerificationComponent (no guard)
/ → redirect to /board
/board → placeholder BoardComponent (AuthGuard) — will be built in Phase 7
```

### 7. Create a placeholder BoardComponent at /board that just shows "Board (coming soon)" — protected by AuthGuard.

### 8. HTTP client configuration:
In app.config.ts, ensure HttpClient is provided with fetch or default HTTP backend.
All API calls must include { withCredentials: true } to send cookies cross-origin.
Create a base URL constant: environment.apiUrl = 'http://localhost:5000'

Do not build any board or ticket UI yet.
```

---

**agent.md update after 2.4:**

```markdown
## Implemented Screens
/signup — Sign-up form
/login — Login form
/verify-email — Email verification result (reads ?token= from URL)
/resend-verification — Resend verification email form
/board — Placeholder (protected by AuthGuard)

## Current Status
Phase 2.4 complete — Full auth flow in Angular. Guards protecting routes. Session checked on startup.

## What Was Last Done
Phase 2.4: AuthService, AuthGuard, GuestGuard, HTTP interceptor, all auth screens in Angular.

## What Is Next
Phase 3.1 — Teams: backend entity, migration, CRUD endpoints
```

---

## Phase 3 — Teams

### Phase 3.1 — Teams Backend

**Goal:** Team entity and full CRUD API. Team deletion blocked (409) if tickets or epics exist. Team names are unique case-insensitively.

**Expected outputs:**
- `Models/Team.cs`
- Migration
- `Controllers/TeamsController.cs` with GET /api/teams, POST, PUT /{id}, DELETE /{id}
- DTOs for team requests/responses

---

**Claude Code Prompt 3.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 3.1 — Teams Backend

### 1. Create Models/Team.cs:
```csharp
public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    // Navigation properties (Epics and Tickets added in later phases)
}
```

### 2. Update ApplicationDbContext:
- Add DbSet<Team> Teams
- In OnModelCreating: add unique index on Team.Name using a collation or just store/compare as lowercase

### 3. Create migration: AddTeams

### 4. Create DTOs/Teams/:
- TeamResponse.cs: { Id, Name, CreatedAt, ModifiedAt }
- CreateTeamRequest.cs: { Name }
- UpdateTeamRequest.cs: { Name }

### 5. Create Controllers/TeamsController.cs with [Authorize] on the controller:

**GET /api/teams:**
- Return all teams ordered by Name ascending
- Response: TeamResponse[]

**POST /api/teams:**
- Validate: Name not empty after trim
- Normalize name: trim (store as-is but compare case-insensitively)
- Check uniqueness (case-insensitive): if exists → 409 with { "error": "A team with this name already exists." }
- Create team with CreatedAt = ModifiedAt = UtcNow
- Return 201 with TeamResponse

**PUT /api/teams/{id}:**
- Find team or 404
- Validate and normalize name
- Check uniqueness excluding current team
- Update Name and ModifiedAt = UtcNow
- Return 200 with TeamResponse

**DELETE /api/teams/{id}:**
- Find team or 404
- Check if team has any tickets → if yes, return 409 { "error": "Cannot delete a team that contains tickets." }
- Check if team has any epics → if yes, return 409 { "error": "Cannot delete a team that contains epics." }
- (Tickets and Epics DbSets don't exist yet — add placeholder checks that will be filled in when those entities exist. For now, skip the check and add a TODO comment.)
- Delete team
- Return 204 No Content

### 6. Note: The 409 deletion check for tickets and epics requires those DbSets to exist. Add a TODO comment in the delete method. We will complete these checks in Phase 5 after Tickets are added.
```

---

**agent.md update after 3.1:**

```markdown
## Database Schema
Teams (Id UUID PK, Name VARCHAR UNIQUE, CreatedAt TIMESTAMPTZ, ModifiedAt TIMESTAMPTZ)

## Implemented Endpoints
(add)
GET /api/teams → TeamResponse[] (protected)
POST /api/teams → 201 TeamResponse, 409 on duplicate name (protected)
PUT /api/teams/{id} → 200 TeamResponse, 404, 409 (protected)
DELETE /api/teams/{id} → 204, 404, 409 if has tickets/epics — TODO: checks pending (protected)

## Current Status
Phase 3.1 complete — Teams CRUD API done. Deletion guard has TODO for tickets/epics checks.

## What Was Last Done
Phase 3.1: Team model, migration, TeamsController with full CRUD.

## What Is Next
Phase 3.2 — Teams management screen in Angular
```

---

### Phase 3.2 — Teams Angular Screen

**Goal:** A team management screen where users can create, rename, and delete teams. Validation messages shown for all errors including the 409 deletion conflict.

---

**Claude Code Prompt 3.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 3.2 — Teams Angular Screen

### 1. Create src/app/core/services/teams.service.ts:
- getTeams(): Observable<Team[]>
- createTeam(name: string): Observable<Team>
- updateTeam(id: string, name: string): Observable<Team>
- deleteTeam(id: string): Observable<void>
- All calls with { withCredentials: true }

### 2. Create Team model interface in src/app/core/models/team.model.ts:
```typescript
export interface Team {
  id: string;
  name: string;
  createdAt: string;
  modifiedAt: string;
}
```

### 3. Create TeamsComponent at /teams (protected by AuthGuard):
Use Angular Material:
- Page title: "Teams"
- A simple list (mat-list or mat-table) showing team names and their created date
- An "Add Team" button that opens a mat-dialog with a name input field
- Each team row has a rename (pencil icon) and delete (trash icon) button
- Rename opens a dialog pre-filled with current name
- Delete shows a confirmation dialog: "Are you sure you want to delete [team name]?"

**Error handling:**
- If POST/PUT returns 409 → show error inside the dialog: "A team with this name already exists."
- If DELETE returns 409 → close confirmation dialog and show a mat-snackbar: "Cannot delete this team because it still contains tickets or epics."
- Show loading spinner while requests are in flight
- Show empty state if no teams exist: "No teams yet. Create your first team."

### 4. Add /teams route to app routing with AuthGuard.

### 5. Add a navigation link to /teams in the app shell (header or sidebar — keep it simple for now, a basic nav bar with links to Board and Teams).

### 6. Create a minimal AppShellComponent or update AppComponent to show a header with:
- App name: "Ticketing System"
- Nav links: Board, Teams, Epics
- User email from AuthService.currentUser$
- Logout button that calls AuthService.logout() and navigates to /login
```

---

**agent.md update after 3.2:**

```markdown
## Implemented Screens
(add)
/teams — Team management screen (list, create, rename, delete with error handling)

## Current Status
Phase 3.2 complete — Teams screen in Angular with full CRUD and error handling.

## What Was Last Done
Phase 3.2: TeamsService, TeamsComponent with dialogs, Angular Material list UI, nav header.

## What Is Next
Phase 4.1 — Epics backend: entity, migration, CRUD endpoints
```

---

## Phase 4 — Epics

### Phase 4.1 — Epics Backend

**Goal:** Epic entity scoped to a team. Full CRUD. Epic deletion blocked if tickets reference it. Team cannot be changed after creation.

---

**Claude Code Prompt 4.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 4.1 — Epics Backend

### 1. Create Models/Epic.cs:
```csharp
public class Epic
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    // Tickets navigation added in Phase 5
}
```

### 2. Update ApplicationDbContext:
- Add DbSet<Epic> Epics
- In OnModelCreating: Epic has FK to Team (restrict delete — cannot delete team with epics)

### 3. Update Team model to include:
```csharp
public ICollection<Epic> Epics { get; set; } = new List<Epic>();
```

### 4. Create migration: AddEpics

### 5. Update TeamsController DELETE /{id}:
- Replace the TODO comment with an actual check: if any Epics exist for this team → 409

### 6. Create DTOs/Epics/:
- EpicResponse.cs: { Id, TeamId, TeamName, Title, Description, CreatedAt, ModifiedAt }
- CreateEpicRequest.cs: { TeamId, Title, Description? }
- UpdateEpicRequest.cs: { Title, Description? }

### 7. Create Controllers/EpicsController.cs with [Authorize]:

**GET /api/epics?teamId={teamId}:**
- Required query param: teamId
- Return epics for that team ordered by Title
- Response: EpicResponse[]

**POST /api/epics:**
- Validate: Title not empty after trim, TeamId references existing team
- TeamId is set on creation and cannot be changed
- CreatedAt = ModifiedAt = UtcNow
- Return 201 with EpicResponse

**PUT /api/epics/{id}:**
- Find epic or 404
- Update Title and Description only (TeamId is immutable)
- ModifiedAt = UtcNow
- Return 200 with EpicResponse

**DELETE /api/epics/{id}:**
- Find epic or 404
- Check if any tickets reference this epic → 409 { "error": "Cannot delete an epic that has tickets referencing it." }
- (Tickets don't exist yet — add TODO comment, will complete in Phase 5)
- Delete and return 204
```

---

**agent.md update after 4.1:**

```markdown
## Database Schema
Epics (Id UUID PK, TeamId UUID FK→Teams RESTRICT, Title VARCHAR, Description TEXT NULL, CreatedAt TIMESTAMPTZ, ModifiedAt TIMESTAMPTZ)

## Implemented Endpoints
(add)
GET /api/epics?teamId= → EpicResponse[] (protected)
POST /api/epics → 201, 400, 404 (protected)
PUT /api/epics/{id} → 200, 404 (protected)
DELETE /api/epics/{id} → 204, 404, 409 — TODO: ticket check pending (protected)

## Current Status
Phase 4.1 complete — Epics CRUD API. Team deletion guard now enforces epic check.

## What Was Last Done
Phase 4.1: Epic model, migration, EpicsController. Teams delete now checks for epics.

## What Is Next
Phase 4.2 — Epics management screen in Angular
```

---

### Phase 4.2 — Epics Angular Screen

**Goal:** Epic management screen. Team selector filters epics. Create/edit/delete with proper error states.

---

**Claude Code Prompt 4.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 4.2 — Epics Angular Screen

### 1. Create src/app/core/models/epic.model.ts:
```typescript
export interface Epic {
  id: string;
  teamId: string;
  teamName: string;
  title: string;
  description?: string;
  createdAt: string;
  modifiedAt: string;
}
```

### 2. Create src/app/core/services/epics.service.ts:
- getEpics(teamId: string): Observable<Epic[]>
- createEpic(teamId: string, title: string, description?: string): Observable<Epic>
- updateEpic(id: string, title: string, description?: string): Observable<Epic>
- deleteEpic(id: string): Observable<void>

### 3. Create EpicsComponent at /epics (AuthGuard):
- A team selector dropdown (mat-select) at the top populated from TeamsService.getTeams()
- When a team is selected, load and display its epics in a mat-table or list
- Columns: Title, Description (truncated), Modified date, Actions (edit, delete)
- "Add Epic" button — opens mat-dialog with: team (read-only, shows selected team name), title input, description textarea
- Edit button — opens dialog pre-filled
- Delete button — confirmation dialog, on 409 show snackbar "Cannot delete: tickets still reference this epic."
- Empty state: "No epics for this team yet."
- Loading state while fetching

### 4. Note on team selector:
- When the page loads, if no team is selected show: "Select a team to view its epics."
- Persist selected team in URL query param ?teamId= so the page is shareable/refreshable

### 5. Add /epics route to app routing.
```

---

**agent.md update after 4.2:**

```markdown
## Implemented Screens
(add)
/epics — Epic management screen (team-filtered list, create/edit/delete)

## Current Status
Phase 4.2 complete — Epics screen fully functional.

## What Was Last Done
Phase 4.2: EpicsService, EpicsComponent with team selector, dialogs, error handling.

## What Is Next
Phase 5.1 — Tickets backend: entity, migration, CRUD endpoints with all validations
```

---

## Phase 5 — Tickets

### Phase 5.1 — Tickets Backend

**Goal:** Ticket entity with all fields. Full CRUD. Backend enforces: epic-team constraint, enum validation, `modified_at` only advances on actual changes, team change clears epic.

---

**Claude Code Prompt 5.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 5.1 — Tickets Backend

### 1. Create Models/Ticket.cs:
```csharp
public class Ticket
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public Guid? EpicId { get; set; }
    public Epic? Epic { get; set; }
    public string Type { get; set; } = string.Empty;      // "bug" | "feature" | "fix"
    public string State { get; set; } = string.Empty;     // "new" | "ready_for_implementation" | "in_progress" | "ready_for_acceptance" | "done"
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
```

### 2. Valid enum values (store as constants or static class):
- Types: bug, feature, fix
- States: new, ready_for_implementation, in_progress, ready_for_acceptance, done

### 3. Update ApplicationDbContext:
- Add DbSet<Ticket> Tickets
- FK to Team (restrict delete — cannot delete team with tickets)
- FK to Epic (nullable, restrict delete — cannot delete epic with tickets)
- FK to User (CreatedBy, restrict)

### 4. Update Team model:
```csharp
public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
```

### 5. Update Epic model:
```csharp
public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
```

### 6. Create migration: AddTickets

### 7. Update TeamsController DELETE /{id}: replace TODO with actual tickets check.
### 8. Update EpicsController DELETE /{id}: replace TODO with actual tickets check.

### 9. Create DTOs/Tickets/:
- TicketResponse.cs: { Id, TeamId, TeamName, EpicId?, EpicTitle?, Type, State, Title, Body, CreatedAt, ModifiedAt, CreatedById, CreatedByEmail }
- CreateTicketRequest.cs: { TeamId, EpicId?, Type, Title, Body } — State defaults to "new"
- UpdateTicketRequest.cs: { TeamId, EpicId?, Type, State, Title, Body }

### 10. Create Controllers/TicketsController.cs with [Authorize]:

**GET /api/tickets?teamId={teamId}:**
- Required: teamId
- Optional filters: type, epicId, search (case-insensitive substring on title)
- All filters combined with AND
- Order by ModifiedAt descending
- Include: TeamName, EpicTitle, CreatedByEmail
- Return TicketResponse[]

**GET /api/tickets/{id}:**
- Return full TicketResponse or 404

**POST /api/tickets:**
- Validate: TeamId exists, Type is valid enum, Title not empty, Body not empty
- If EpicId provided: validate epic exists AND epic.TeamId == ticket.TeamId → else 400 "Epic does not belong to the specified team."
- State defaults to "new"
- CreatedById from current user claim (HttpContext.User)
- CreatedAt = ModifiedAt = UtcNow
- Return 201 TicketResponse

**PUT /api/tickets/{id}:**
- Find ticket or 404
- Validate Type, State are valid enums
- If TeamId is changing: set EpicId = null (clear epic on team change)
- If EpicId provided: validate epic belongs to the (new) team
- ModifiedAt logic: compare each field to current values. Only set ModifiedAt = UtcNow if at least one field actually changed. Saving identical values must NOT advance ModifiedAt.
- Return 200 TicketResponse

**DELETE /api/tickets/{id}:**
- Find ticket or 404
- Delete ticket (cascade deletes comments — configure in EF)
- Return 204
```

---

**agent.md update after 5.1:**

```markdown
## Database Schema
Tickets (Id UUID PK, TeamId UUID FK→Teams RESTRICT, EpicId UUID? FK→Epics RESTRICT, Type VARCHAR, State VARCHAR, Title VARCHAR, Body TEXT, CreatedAt TIMESTAMPTZ, ModifiedAt TIMESTAMPTZ, CreatedById UUID FK→Users RESTRICT)

## Implemented Endpoints
(add)
GET /api/tickets?teamId=&type=&epicId=&search= → TicketResponse[] (protected)
GET /api/tickets/{id} → TicketResponse (protected)
POST /api/tickets → 201, 400 with validations (protected)
PUT /api/tickets/{id} → 200, modified_at only advances on real changes (protected)
DELETE /api/tickets/{id} → 204, cascades comments (protected)

## Notes
- Team deletion now fully guarded (tickets + epics checks complete)
- Epic deletion now fully guarded (tickets check complete)
- modified_at logic: only updates when a field value actually changes

## Current Status
Phase 5.1 complete — Tickets CRUD with all validations. All deletion guards complete.

## What Was Last Done
Phase 5.1: Ticket model, migration, TicketsController with all business rules. Fixed deletion guards in Teams and Epics.

## What Is Next
Phase 5.2 — Ticket create/edit/detail view in Angular
```

---

### Phase 5.2 — Ticket Create/Edit/Detail Angular View

**Goal:** A ticket detail page where users can view all fields, edit them, and delete the ticket. Accessible from the board. Team change clears epic field automatically.

---

**Claude Code Prompt 5.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 5.2 — Ticket Create/Edit/Detail Angular View

### 1. Create src/app/core/models/ticket.model.ts:
```typescript
export type TicketType = 'bug' | 'feature' | 'fix';
export type TicketState = 'new' | 'ready_for_implementation' | 'in_progress' | 'ready_for_acceptance' | 'done';

export const TICKET_STATE_LABELS: Record<TicketState, string> = {
  new: 'New',
  ready_for_implementation: 'Ready for Implementation',
  in_progress: 'In Progress',
  ready_for_acceptance: 'Ready for Acceptance',
  done: 'Done'
};

export interface Ticket {
  id: string;
  teamId: string;
  teamName: string;
  epicId?: string;
  epicTitle?: string;
  type: TicketType;
  state: TicketState;
  title: string;
  body: string;
  createdAt: string;
  modifiedAt: string;
  createdById: string;
  createdByEmail: string;
}
```

### 2. Create src/app/core/services/tickets.service.ts:
- getTickets(teamId: string, filters?: {type?, epicId?, search?}): Observable<Ticket[]>
- getTicket(id: string): Observable<Ticket>
- createTicket(data: CreateTicketDto): Observable<Ticket>
- updateTicket(id: string, data: UpdateTicketDto): Observable<Ticket>
- deleteTicket(id: string): Observable<void>

### 3. Create TicketDetailComponent at /tickets/new and /tickets/:id (AuthGuard):

**View mode (/tickets/:id):**
- Show all ticket fields: title, body, type badge, state badge, team, epic (if set), created by, created at, modified at
- "Edit" button switches to edit mode
- "Delete" button with confirmation dialog → on confirm call deleteTicket → navigate to /board

**Edit mode:**
- Inline edit on the same page (no separate route)
- Fields: Title (text input), Body (textarea), Type (mat-select: Bug/Feature/Fix), State (mat-select with human-readable labels), Team (mat-select from teams list), Epic (mat-select filtered to selected team's epics)
- When Team changes: clear Epic field and reload epics for new team
- Save button → PUT /api/tickets/{id}
- Cancel button → revert to view mode
- Show validation errors inline

**Create mode (/tickets/new):**
- Same form as edit but with no existing values
- Team and Epic dropdowns as above
- State is not shown (defaults to "new" on backend)
- On success → navigate to /tickets/{newId}

### 4. Add routes:
- /tickets/new → TicketDetailComponent (create mode)
- /tickets/:id → TicketDetailComponent (view/edit mode)

### 5. Navigation: Add a "New Ticket" button on the placeholder board page for now.
```

---

**agent.md update after 5.2:**

```markdown
## Implemented Screens
(add)
/tickets/new — Create ticket form
/tickets/:id — View and edit ticket detail

## Current Status
Phase 5.2 complete — Ticket create/edit/view screens. Team change clears epic.

## What Was Last Done
Phase 5.2: TicketsService, TicketDetailComponent with create/view/edit modes.

## What Is Next
Phase 6.1 — Comments backend and frontend
```

---

## Phase 6 — Comments

### Phase 6.1 — Comments Backend and Frontend

**Goal:** Authenticated users can add comments to a ticket. Comments display chronologically. Comment body must be non-empty. Adding a comment does NOT update ticket's `modified_at`.

---

**Claude Code Prompt 6.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 6.1 — Comments Backend and Frontend

### BACKEND:

### 1. Create Models/Comment.cs:
```csharp
public class Comment
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

### 2. Update ApplicationDbContext:
- Add DbSet<Comment> Comments
- Comment FK to Ticket with cascade delete (delete ticket → delete comments)
- Comment FK to User (restrict)

### 3. Create migration: AddComments

### 4. Create DTOs/Comments/:
- CommentResponse.cs: { Id, TicketId, AuthorId, AuthorEmail, Body, CreatedAt }
- CreateCommentRequest.cs: { Body }

### 5. Add comment endpoints to a new CommentsController.cs (or add to TicketsController):

**GET /api/tickets/{ticketId}/comments:**
- Verify ticket exists or 404
- Return comments ordered by CreatedAt ascending
- Include AuthorEmail

**POST /api/tickets/{ticketId}/comments:**
- Verify ticket exists or 404
- Validate Body not empty
- AuthorId from current user claims
- CreatedAt = UtcNow
- IMPORTANT: Do NOT update ticket.ModifiedAt
- Return 201 CommentResponse

### FRONTEND:

### 6. Create src/app/core/models/comment.model.ts:
```typescript
export interface Comment {
  id: string;
  ticketId: string;
  authorId: string;
  authorEmail: string;
  body: string;
  createdAt: string;
}
```

### 7. Create src/app/core/services/comments.service.ts:
- getComments(ticketId: string): Observable<Comment[]>
- addComment(ticketId: string, body: string): Observable<Comment>

### 8. Add comments section to TicketDetailComponent:
- Below ticket fields, show a "Comments" section
- List comments chronologically: author email, timestamp, body
- A textarea at the bottom with a "Add Comment" button
- On submit: call addComment, append to list, clear textarea
- Empty state: "No comments yet."
- Loading state while fetching
- Comments are displayed in view mode only (not inside edit mode)
```

---

**agent.md update after 6.1:**

```markdown
## Database Schema
Comments (Id UUID PK, TicketId UUID FK→Tickets CASCADE, AuthorId UUID FK→Users RESTRICT, Body TEXT, CreatedAt TIMESTAMPTZ)

## Implemented Endpoints
(add)
GET /api/tickets/{ticketId}/comments → CommentResponse[] ordered asc (protected)
POST /api/tickets/{ticketId}/comments → 201 CommentResponse, does NOT update ticket.ModifiedAt (protected)

## Current Status
Phase 6.1 complete — Comments on tickets. ModifiedAt isolation confirmed.

## What Was Last Done
Phase 6.1: Comment model, migration, comment endpoints, comments UI on ticket detail.

## What Is Next
Phase 7.1 — Kanban board backend: board query endpoint optimized for board view
```

---

## Phase 7 — Kanban Board

### Phase 7.1 — Board Backend Endpoint

**Goal:** A single efficient endpoint that returns all tickets for a team, grouped or sortable by state, with filtering support. Optimized to handle 100+ tickets.

---

**Claude Code Prompt 7.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 7.1 — Board Backend Endpoint

The existing GET /api/tickets?teamId= already returns what the board needs.
In this phase, verify it handles the board's requirements efficiently.

### 1. Review GET /api/tickets query:
- Ensure it uses IQueryable with deferred execution (no .ToList() before applying filters)
- Filters (type, epicId, search) should be applied as .Where() clauses before .ToListAsync()
- Order by ModifiedAt descending
- Include: TeamName, EpicTitle, CreatedByEmail using .Select() projection (avoid loading full navigation entities just for display names)

### 2. The response is sufficient for the board — no separate board endpoint needed.
The Angular board will group tickets by state client-side after fetching.

### 3. Add pagination consideration:
- For now, do not paginate (the board must show all tickets)
- Add a note in a comment: if ticket count exceeds ~500, consider server-side pagination
- The requirements say the board must remain usable with 100 tickets — ensure the query is a single DB round trip (no N+1)

### 4. Verify the N+1 is avoided:
Use .Select() to project to TicketResponse DTO directly in the query rather than loading entities and then mapping. This is critical for performance with 100+ tickets.

Example projection pattern:
```csharp
var tickets = await _context.Tickets
    .Where(t => t.TeamId == teamId)
    // apply optional filters
    .OrderByDescending(t => t.ModifiedAt)
    .Select(t => new TicketResponse
    {
        Id = t.Id,
        TeamId = t.TeamId,
        TeamName = t.Team.Name,
        EpicId = t.EpicId,
        EpicTitle = t.Epic != null ? t.Epic.Title : null,
        Type = t.Type,
        State = t.State,
        Title = t.Title,
        Body = t.Body,
        CreatedAt = t.CreatedAt,
        ModifiedAt = t.ModifiedAt,
        CreatedById = t.CreatedById,
        CreatedByEmail = t.CreatedBy.Email
    })
    .ToListAsync();
```

### 5. No new migrations needed. No new endpoints needed.
```

---

**agent.md update after 7.1:**

```markdown
## Notes
(add)
GET /api/tickets uses single-query projection to avoid N+1. Handles 100+ tickets efficiently.

## Current Status
Phase 7.1 complete — Board query verified and optimized.

## What Was Last Done
Phase 7.1: Verified and optimized GET /api/tickets with .Select() projection. No N+1.

## What Is Next
Phase 7.2 — Kanban board Angular component with drag-and-drop
```

---

### Phase 7.2 — Kanban Board Angular Component

**Goal:** The primary board screen. Five columns for five states. Drag-and-drop between columns persists state. Error recovery if API call fails. Filtering by type and epic. Title search.

---

**Claude Code Prompt 7.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 7.2 — Kanban Board Angular Component

### 1. Replace the placeholder BoardComponent with the full Kanban board.

### 2. Board layout:
- Header row: Team selector (mat-select) | Search input | Type filter chips (All, Bug, Feature, Fix) | Epic filter (mat-select)
- Below: 5 columns side by side (horizontal scroll on smaller screens)
- Column headers: "New" | "Ready for Implementation" | "In Progress" | "Ready for Acceptance" | "Done"
- Each column contains its tickets as cards
- A "New Ticket" button in the header or in the "New" column

### 3. State-to-column mapping (use TICKET_STATE_LABELS from ticket.model.ts):
```typescript
const BOARD_COLUMNS: TicketState[] = [
  'new',
  'ready_for_implementation',
  'in_progress',
  'ready_for_acceptance',
  'done'
];
```

### 4. Ticket card shows:
- Title (bold)
- Type badge (colored chip: bug=red, feature=blue, fix=orange)
- Epic title (if set, in small text)
- Click opens /tickets/:id in a new route (or a side panel — route navigation is simpler, do that)

### 5. Implement drag-and-drop using Angular CDK DragDrop:
- Each column is a cdkDropList
- Connect all drop lists to each other (cdkDropListConnectedTo)
- On cdkDropped event:
  1. Record the previous state and column
  2. Optimistically move the card to the new column in the UI immediately
  3. Call PUT /api/tickets/{id} with the new state
  4. If the call succeeds: update the local ticket state, done
  5. If the call fails: move the card back to its previous column AND show a mat-snackbar error: "Failed to update ticket state. Please try again."

### 6. Filtering (client-side):
- Apply after tickets are loaded
- Search: case-insensitive substring match on ticket title
- Type filter: show only tickets of selected type
- Epic filter: show only tickets of selected epic
- All filters combined with AND
- When team changes or filters change: re-filter the in-memory ticket list (no extra API call for filter changes)
- When team changes: reload tickets from API

### 7. Loading and empty states:
- While loading: show a spinner in each column area
- If no tickets after filtering: show "No tickets match your filters."
- If no tickets at all: show "No tickets yet. Create your first ticket." with a button

### 8. On team selector load:
- Load teams from TeamsService on component init
- If teams list is empty, show "No teams yet. Create a team first." with link to /teams
- Auto-select first team if only one exists, otherwise show "Select a team"

### 9. Sort within columns: by ModifiedAt descending (already returned in this order from API — maintain order in the array).
```

---

**agent.md update after 7.2:**

```markdown
## Implemented Screens
(update)
/board — Full Kanban board with drag-and-drop, 5 columns, filtering, team selector

## Current Status
Phase 7.2 complete — Kanban board fully functional with drag-and-drop and error recovery.

## What Was Last Done
Phase 7.2: Full Kanban board — CDK DragDrop, optimistic updates, error recovery snap-back, client-side filtering.

## What Is Next
Phase 8.1 — Polish: loading/error/empty states audit across all screens
```

---

## Phase 8 — Polish and Tests

### Phase 8.1 — Loading, Error, and Empty States Audit

**Goal:** Every screen handles loading, error, and empty states gracefully. A browser refresh never loses data. 404 pages handled.

---

**Claude Code Prompt 8.1:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 8.1 — Loading, Error, and Empty States Audit

Go through each screen and ensure:

### 1. Loading states:
- Board: spinner while loading tickets
- Teams: spinner while loading team list
- Epics: spinner while loading epic list
- Ticket detail: spinner while loading ticket
- All spinners use mat-spinner or mat-progress-bar

### 2. Error states:
- If any HTTP call returns an unexpected error (5xx, network error): show a mat-snackbar with "Something went wrong. Please try again."
- The HTTP interceptor should catch unhandled errors globally and show this snackbar

### 3. Empty states (review and confirm all exist):
- Board with no tickets after filters: "No tickets match your filters."
- Board with no tickets at all: "No tickets yet."
- Board with no teams: "Create a team to get started."
- Teams with no teams: "No teams yet."
- Epics with no team selected: "Select a team to view epics."
- Epics with no epics for team: "No epics for this team."

### 4. 404 handling:
- /tickets/:id for a non-existent ticket → show "Ticket not found." with a back link
- Create a simple NotFoundComponent for unmatched routes (**) 

### 5. Browser refresh:
- All routes must work on refresh (Angular routing handles this since it's a SPA, but verify the Docker dev server is configured with `--serve-path / ` or equivalent so deep links work)
- Session check on startup (already done in Phase 2.4) ensures auth state survives refresh

### 6. Form validation UX:
- All forms should show validation errors inline (mat-error) when a field is touched and invalid
- Submit buttons should be disabled while a request is in flight (prevent double-submit)

### 7. No functional changes to backend needed in this phase.
```

---

**agent.md update after 8.1:**

```markdown
## Current Status
Phase 8.1 complete — All loading/error/empty states audited and fixed.

## What Was Last Done
Phase 8.1: Loading spinners, global error snackbar, empty states, 404 page, form validation UX.

## What Is Next
Phase 8.2 — Automated tests: backend business flow test + frontend/API test
```

---

### Phase 8.2 — Automated Tests

**Goal:** At least one backend business logic test and at least one frontend or API integration test. Requirement is minimal — cover the most critical path.

---

**Claude Code Prompt 8.2:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 8.2 — Automated Tests

### BACKEND TEST (xUnit):

### 1. Add a test project:
- dotnet new xunit -n TicketingSystem.Tests
- Add to solution
- Add project reference to TicketingSystem.Api
- Add packages: Microsoft.EntityFrameworkCore.InMemory, Microsoft.AspNetCore.Mvc.Testing

### 2. Write a test for the ticket creation business rule — epic-team constraint:
```
Test: CreateTicket_WithEpicFromDifferentTeam_ReturnsBadRequest
- Setup: create two teams, create an epic on team A
- Action: attempt to create a ticket on team B with the epic from team A
- Assert: result is 400 Bad Request with appropriate error message
```

### 3. Write a test for modified_at behavior:
```
Test: UpdateTicket_WithIdenticalValues_DoesNotAdvanceModifiedAt
- Setup: create a ticket, record its modifiedAt
- Action: PUT the ticket with identical field values
- Assert: modifiedAt has not changed
```

Use in-memory database or a service-layer unit test pattern — whichever is simpler to set up.

### FRONTEND/API TEST (Angular):

### 4. Write an Angular component test for the LoginComponent:
- Test: shows error message when login returns 401
- Use HttpClientTestingModule to mock the HTTP call
- Trigger form submit, mock 401 response, assert error message is displayed

### 5. Optionally, write one Cypress or Playwright E2E test if the setup is straightforward:
- Test: user can register, verify email (mock SMTP or use Mailhog API), log in, and see the board
- This is optional — skip if setup is complex. The two unit tests above satisfy the requirement.

### 6. Document how to run tests in README.md:
- Backend: `dotnet test` from /backend
- Frontend: `ng test` from /frontend
```

---

**agent.md update after 8.2:**

```markdown
## Current Status
Phase 8.2 complete — Backend xUnit tests and Angular component test written.

## What Was Last Done
Phase 8.2: TicketingSystem.Tests project, epic-team constraint test, modifiedAt test, LoginComponent test.

## What Is Next
Phase 8.3 — README and SMTP switching instructions
```

---

### Phase 8.3 — README and SMTP Switching Instructions

**Goal:** Complete README with prerequisites, setup, run instructions, SMTP config guide, and known limitations.

---

**Claude Code Prompt 8.3:**

```
You are implementing a Kanban-style ticketing system. Here is the current project status:

[PASTE agent.md CONTENT HERE]

## Task: Phase 8.3 — Final README

Write a complete README.md at the repo root covering:

### 1. Prerequisites:
- Docker Desktop (Windows/macOS) or Docker Engine + Docker Compose plugin (Linux)
- Nothing else required — no Node.js, .NET SDK, or database needed on the host

### 2. Quick start:
```bash
cp .env.example .env
# Edit .env if needed (defaults work for local dev)
docker compose up --build
```
- Frontend: http://localhost:4200
- Backend API: http://localhost:5000
- Mailhog (email viewer): http://localhost:8025

### 3. First run:
- Register an account at http://localhost:4200/signup
- Open Mailhog at http://localhost:8025 to find the verification email
- Click the verification link
- Log in

### 4. SMTP configuration (switching from Mailhog to a real relay):
Edit your .env file:
```
SMTP_HOST=relay1.dataart.com
SMTP_PORT=25          # or 587 for STARTTLS — confirm with your network admin
SMTP_FROM=noreply@yourdomain.com
SMTP_USERNAME=        # leave empty if the relay doesn't require auth
SMTP_PASSWORD=        # leave empty if the relay doesn't require auth
SMTP_USE_SSL=false    # set to true if using port 465
```
No code changes required. Restart with `docker compose up` after editing .env.

### 5. Running tests:
```bash
# Backend
docker compose run --rm backend dotnet test

# Frontend
docker compose run --rm frontend ng test --watch=false --browsers=ChromeHeadless
```

### 6. Environment variables reference table:
Document every variable in .env.example with its purpose and default.

### 7. Architecture overview:
One paragraph describing the three-tier SPA architecture and container layout.

### 8. Known limitations / out of scope:
Reference the requirements doc for what was explicitly excluded.
```

---

**agent.md update after 8.3 (final state):**

```markdown
## Current Status
COMPLETE — All phases implemented and tested.

## What Was Last Done
Phase 8.3: Final README with SMTP switching instructions, test commands, quick start guide.

## What Is Next
Nothing. Project is complete. Run `docker compose up --build` from the repo root.
```

---

## Stretch Features (Optional — After Core is Complete)

These are listed in the requirements as optional. Implement only after all 8 phases are done and working.

**Password reset flow:**
- Prompt: "Add a password reset flow. User requests reset via email, receives a time-limited single-use token link, sets a new password. Follow the same token pattern used for email verification. Add POST /api/auth/forgot-password and POST /api/auth/reset-password endpoints, and the corresponding Angular screens at /forgot-password and /reset-password."

**Edit/delete own comments:**
- Prompt: "Add edit and delete for comments. Users can only edit or delete their own comments. Add PUT /api/tickets/{ticketId}/comments/{commentId} and DELETE endpoints. In the Angular comments section, show edit/delete buttons only for comments where authorId matches the current user's id."

**Ticket activity history:**
- Prompt: "Add a ticket activity/history log. When a ticket's state or fields change, record a TicketHistory entry with: ticketId, userId, changedAt, fieldName, oldValue, newValue. Display this history on the ticket detail page below comments."

---

## Common Pitfalls to Watch For

- **CORS + Cookies:** The CORS policy must include `.AllowCredentials()` and an explicit origin (not wildcard). Angular requests must include `{ withCredentials: true }`. If cookies aren't being sent, this is almost always the cause.
- **modified_at logic:** The PUT ticket handler must compare field by field before deciding to update `ModifiedAt`. Do not just always set it to `UtcNow`.
- **Epic-team constraint:** Both frontend (clear epic on team change) and backend (reject mismatched epic) must enforce this.
- **Single-use tokens:** Verification tokens must be marked `IsUsed = true` immediately on successful verification. The resend endpoint must invalidate all previous tokens.
- **EF Core cascade:** Comments should cascade-delete with their ticket. Teams and Epics use restrict (no cascade) to force the 409 guard.
- **No seed data:** On a fresh database, after migrations run, there must be zero rows in Users, Teams, Epics, Tickets, Comments.
- **Cookie on cross-origin:** `SameSite=Lax` works for same-origin navigation but may need `SameSite=None; Secure` if you later put behind HTTPS. For local HTTP dev, Lax is fine.
