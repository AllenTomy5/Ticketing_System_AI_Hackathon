# STATUS.md — Live Project State

> **Read this file FIRST in every session.** Trust it as the index; only open specific files relevant to the current module.
>
> **Update this file LAST before ending every session** — finished or mid-module. An out-of-date status file is worse than none.

---

## Snapshot

- **Last updated:** 2026-07-07 (M2.1 complete)
- **Current module:** M2.2 — Teams Angular screens
- **Overall progress:** 6 / 17 modules complete
- **Last commit:** *(pending — commit M2.1 after this update)*

---

## Current Module In Progress

```
Module: M2.2 — Teams Angular screens
Started: <not yet started>
Checklist:
  [ ] core/ — auth guard (redirect to login if unauthenticated), HTTP setup with withCredentials:true, auth service (login/logout/me)
  [ ] teams/ — list page, create/edit dialog, delete with confirmation
  [ ] 409 on delete shows readable message (not browser alert); 409 on duplicate name handled
  [ ] Route guard: unauthenticated user redirected to login
  [ ] Angular Material components; SCSS
Blockers / open questions: This is the FIRST frontend module — the Angular app is still the bare `ng new` scaffold (empty routes). Need auth screens (login/register/verify) too, or at least login, before teams screens are reachable. MODULES.md scopes M2.2 to teams + auth guard; login screen may need to come first or be built alongside. Confirm scope with user: build minimal login UI as part of M2.2, or treat auth screens as implied prerequisite.
Next concrete step: Set up Angular core (HTTP withCredentials, auth service, guard) + a minimal login screen, then Teams list/dialog
```

---

## Completed Modules

| Module | Summary | Key files | Date |
|---|---|---|---|
| M0.1 | Repo scaffold + Docker Compose (4 services) + `/health` endpoint + CORS. Angular scaffolded with Material/CDK. | `docker-compose.yml`, `backend/Dockerfile`, `backend/TicketingSystem.Api/Program.cs`, `frontend/` scaffold | 2026-06-29 |
| M0.2 | EF Core 8 + Npgsql wired to Postgres. Empty `InitialCreate` migration auto-applied on startup via `MigrateAsync()`. Verified: migration applied, `/health` 200, DB schema-only. | `Data/ApplicationDbContext.cs`, `Data/DesignTimeDbContextFactory.cs`, `Data/Migrations/*_InitialCreate.cs`, `Program.cs`, `TicketingSystem.Api.csproj` | 2026-07-06 |
| M1.1 | User registration with Argon2id (Isopoh). `User` entity + unique email index + `AddUsers` migration. `POST /api/auth/register`. Verified live: 201 / 409 duplicate (case-insensitive) / 400 invalid; hash is `$argon2id$...`; `IsEmailVerified=false`. | `Models/User.cs`, `Services/AuthService.cs` (+`IAuthService`), `Controllers/AuthController.cs`, `DTOs/Auth/*`, `Data/Migrations/*_AddUsers.cs` | 2026-07-06 |
| M1.2 | Email verification via Mailpit + MailKit. `VerificationToken` entity (single-use, 24h) + `AddVerificationTokens` migration. Register issues token+email; `GET verify-email`, `POST resend-verification`. Verified live: email in Mailpit, verify→`IsEmailVerified=t`, reuse/expired→400, resend invalidates old & new works. | `Models/VerificationToken.cs`, `Services/EmailService.cs` (+`IEmailService`), `Options/SmtpOptions.cs`, `AuthService.cs`, `AuthController.cs`, `DTOs/Auth/ResendVerificationRequest.cs`, `Data/Migrations/*_AddVerificationTokens.cs` | 2026-07-07 |
| M1.3 | Cookie session auth (built-in `AddCookie`, `ts_session`, HttpOnly/Lax, 401/403 not redirects). `POST login` (Argon2.Verify), `POST logout`, `GET me` ([Authorize]). Verified live: verified→200+cookie, unverified→403, wrong pw / unknown→401, logout→stale cookie 401, me 200/401. | `Program.cs` (auth), `AuthController.cs`, `AuthService.cs` (LoginAsync, GetByIdAsync), `DTOs/Auth/LoginRequest.cs` | 2026-07-07 |
| M2.1 | Teams CRUD API ([Authorize], controller-direct). `Team` entity + unique name index + `AddTeams` migration. GET list/{id}, POST, PUT, DELETE. Verified live: 401 without cookie, 201/200/204/404, duplicate name→409. Delete epic/ticket guard stubbed (TODO for M3.1/M4.1). | `Models/Team.cs`, `Controllers/TeamsController.cs`, `DTOs/Teams/*`, `Data/Migrations/*_AddTeams.cs` | 2026-07-07 |

*Note: M0.1's "all containers start via `docker compose up --build`" was reported working in `agent.md` on 2026-06-29 but was **not** re-verified during this reconciliation pass. All required scaffold files are present on disk.*

---

## Codebase Map (actual current structure)

```
/
├── docker-compose.yml            # 4 services: db (pg16), mailhog, backend, frontend
├── .env / .env.example / .gitignore
├── README.md
├── CLAUDE.md / MODULES.md / STATUS.md / DECISIONS.md   # project docs (root)
├── agent.md                      # LEGACY status doc — superseded by STATUS.md (see Known Issues)
├── hackathon-ticketing-implementation-plan.md          # original 66KB plan
├── files/                        # empty (docs were moved to root)
├── files.zip                     # zipped copy of the docs
├── backend/
│   ├── Dockerfile                # multi-stage, .NET 8 SDK -> aspnet runtime, port 5000
│   ├── TicketingSystem.slnx      # NOTE: .slnx, not .sln (see Deviations)
│   └── TicketingSystem.Api/
│       ├── TicketingSystem.Api.csproj   # net8.0 + Npgsql.EFCore 8.0.11 + EFCore.Design 8.0.11
│       ├── Program.cs            # DbContext + MigrateAsync on startup, CORS, MapGet /health
│       ├── Data/
│       │   ├── ApplicationDbContext.cs        # DbSets: User, VerificationToken, Team + config
│       │   ├── DesignTimeDbContextFactory.cs  # for `dotnet ef` on host
│       │   └── Migrations/                    # InitialCreate, AddUsers, AddVerificationTokens, AddTeams + snapshot
│       ├── Models/{User,VerificationToken,Team}.cs
│       ├── Options/SmtpOptions.cs             # bound from SMTP_* env in Program.cs
│       ├── Services/{IAuthService,AuthService}.cs, {IEmailService,EmailService}.cs
│       ├── Controllers/{AuthController,TeamsController}.cs
│       ├── DTOs/Auth/{RegisterRequest,UserResponse,ResendVerificationRequest,LoginRequest}.cs
│       ├── DTOs/Teams/{CreateTeamRequest,UpdateTeamRequest,TeamResponse}.cs
│       ├── appsettings.json / appsettings.Development.json
│       └── Properties/launchSettings.json
└── frontend/                     # Angular 21, Material/CDK 22
    ├── Dockerfile
    ├── package.json / angular.json / tsconfig*.json
    └── src/
        ├── main.ts / index.html / styles.scss
        ├── environments/ (environment.ts, environment.prod.ts)
        └── app/ (app.ts, app.config.ts, app.routes.ts [empty], app.html, app.scss, app.spec.ts)
```

*Not yet created (later modules): `backend/.../Middleware/`; frontend feature folders (`core/`, `shared/`, `auth/`, `teams/`, `epics/`, `tickets/`, `board/`).*

---

## Key Entities / Models Implemented

- **User** (`Models/User.cs`): `Id` (Guid, PK), `Email` (string, unique index, normalized lowercase, max 320), `PasswordHash` (string, Argon2id), `IsEmailVerified` (bool, default false), `CreatedAt` (DateTime UTC).
- **VerificationToken** (`Models/VerificationToken.cs`): `Id` (Guid, PK), `UserId` (Guid, FK→User, cascade), `Token` (string, unique index, hex, max 128), `ExpiresAt` (DateTime UTC), `IsUsed` (bool), `CreatedAt` (DateTime UTC). Single-use, 24h lifetime.
- **Team** (`Models/Team.cs`): `Id` (Guid, PK), `Name` (string, unique index, trimmed, max 100), `CreatedAt` (DateTime UTC).

---

## Implemented API Endpoints

- `GET /health` → 200 `"healthy"`
- `POST /api/auth/register` → 201 (UserResponse) · 409 duplicate email · 400 validation (invalid email / password < 8 chars). Also issues a verification token + sends email.
- `GET /api/auth/verify-email?token=...` → 200 (sets `IsEmailVerified=true`) · 400 invalid/used/expired
- `POST /api/auth/resend-verification` → 200 always (generic message; invalidates prior tokens, sends new if unverified account exists)
- `POST /api/auth/login` → 200 + `ts_session` cookie (verified) · 401 (bad creds / unknown email) · 403 (unverified)
- `POST /api/auth/logout` → 200, clears cookie
- `GET /api/auth/me` → 200 (UserResponse, `[Authorize]`) · 401 when not authenticated
- **Teams** (all `[Authorize]`, 401 without cookie):
  - `GET /api/teams` → 200 (list) · `GET /api/teams/{id}` → 200 · 404
  - `POST /api/teams` → 201 · 409 duplicate name
  - `PUT /api/teams/{id}` → 200 · 404 · 409 duplicate name
  - `DELETE /api/teams/{id}` → 204 · 404 (epic/ticket 409 guard TODO — M3.1/M4.1)

---

## Known Deviations from Original Plan

- **Solution file is `TicketingSystem.slnx`**, not `TicketingSystem.sln` as shown in CLAUDE.md/MODULES.md — the new SDK-generated format. Backend Dockerfile references the `.csproj` directly, so this doesn't affect the Docker build.
- **Angular is v21, Material/CDK v22** (installed with `--legacy-peer-deps`). CLAUDE.md only says "latest", so not a true conflict — recorded for clarity.
- **M2.1 Teams DELETE epic/ticket 409 guard is stubbed** (TODO in `TeamsController.Delete`). Epics/Tickets tables don't exist until M3.1/M4.1. Must be completed then, and the M2.1 acceptance criterion re-verified.

---

## Known Issues / TODOs

- *(none currently)*

*Resolved 2026-07-06: git initialized; legacy `agent.md` deleted (STATUS.md is now sole source of truth); empty `files/` folder and stale `files.zip` removed; `.gitignore` hardened to exclude `.env.local`/`.env.*.local`/`.claude/`.*

---

## Environment / Setup Notes (non-secret only)

- **Run:** `docker compose up --build` from repo root
- **Frontend:** http://localhost:4200
- **Backend:** http://localhost:5000
- **Mailpit UI:** http://localhost:8025
- **DB:** PostgreSQL 16 on port 5432 (internal), credentials in `.env`
- **Auth:** Cookie-based — Angular requests must include `{ withCredentials: true }`
- **Dev mail catcher:** Mailpit (`axllent/mailpit`), not Mailhog (unmaintained). SMTP 1025, UI 8025.
- **Switch SMTP to production:** In `.env`, set `SMTP_HOST=relay1.dataart.com` and `SMTP_PORT=<port>`. **No credentials needed** (leave `SMTP_USERNAME`/`SMTP_PASSWORD` empty) as long as all recipients are `@dataart.com`. EmailService skips auth when username is empty.

---

## Reconciliation Log

- **2026-07-06** — First reconciliation. Verified actual disk state against both `agent.md` and the template `STATUS.md`. Confirmed only M0.1 is complete (scaffold + `/health` present); M0.2 not started (no EF/Npgsql packages, no DbContext/migrations). Recorded deviations (`.slnx`, Angular 21/22) and issues (no git, legacy `agent.md`, stale `files/`+`files.zip`). Next check due after ~M2.2.
