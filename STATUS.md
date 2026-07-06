# STATUS.md — Live Project State

> **Read this file FIRST in every session.** Trust it as the index; only open specific files relevant to the current module.
>
> **Update this file LAST before ending every session** — finished or mid-module. An out-of-date status file is worse than none.

---

## Snapshot

- **Last updated:** 2026-07-06 (M1.1 complete)
- **Current module:** M1.2 — Email verification flow
- **Overall progress:** 3 / 17 modules complete
- **Last commit:** *(pending — commit M1.1 after this update)*

---

## Current Module In Progress

```
Module: M1.2 — Email verification flow
Started: <not yet started>
Checklist:
  [ ] Models/VerificationToken.cs (Id, UserId FK, Token, ExpiresAt, IsUsed, CreatedAt) + DbSet + migration
  [ ] Services/EmailService.cs — send via SMTP (Mailhog); config from SMTP_* env vars; link uses APP_BASE_URL
  [ ] POST /api/auth/register also creates a token + sends verification email
  [ ] GET /api/auth/verify-email?token=... validates (single-use, 24h expiry) and sets IsEmailVerified=true
  [ ] POST /api/auth/resend-verification invalidates old tokens + sends a new one
  [ ] Acceptance: email visible in Mailhog; verify link works; reused token -> 400; expired token -> 400; resend invalidates previous
Blockers / open questions: Choose SMTP client (built-in System.Net.Mail.SmtpClient vs MailKit). MailKit is a new package -> ask user first per CLAUDE.md.
Next concrete step: Decide SMTP client, then create VerificationToken model + EmailService
```

---

## Completed Modules

| Module | Summary | Key files | Date |
|---|---|---|---|
| M0.1 | Repo scaffold + Docker Compose (4 services) + `/health` endpoint + CORS. Angular scaffolded with Material/CDK. | `docker-compose.yml`, `backend/Dockerfile`, `backend/TicketingSystem.Api/Program.cs`, `frontend/` scaffold | 2026-06-29 |
| M0.2 | EF Core 8 + Npgsql wired to Postgres. Empty `InitialCreate` migration auto-applied on startup via `MigrateAsync()`. Verified: migration applied, `/health` 200, DB schema-only. | `Data/ApplicationDbContext.cs`, `Data/DesignTimeDbContextFactory.cs`, `Data/Migrations/*_InitialCreate.cs`, `Program.cs`, `TicketingSystem.Api.csproj` | 2026-07-06 |
| M1.1 | User registration with Argon2id (Isopoh). `User` entity + unique email index + `AddUsers` migration. `POST /api/auth/register`. Verified live: 201 / 409 duplicate (case-insensitive) / 400 invalid; hash is `$argon2id$...`; `IsEmailVerified=false`. | `Models/User.cs`, `Services/AuthService.cs` (+`IAuthService`), `Controllers/AuthController.cs`, `DTOs/Auth/*`, `Data/Migrations/*_AddUsers.cs` | 2026-07-06 |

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
│       │   ├── ApplicationDbContext.cs        # DbSet<User> + unique email index
│       │   ├── DesignTimeDbContextFactory.cs  # for `dotnet ef` on host
│       │   └── Migrations/                    # InitialCreate (empty), AddUsers + snapshot
│       ├── Models/User.cs
│       ├── Services/{IAuthService,AuthService}.cs
│       ├── Controllers/AuthController.cs
│       ├── DTOs/Auth/{RegisterRequest,UserResponse}.cs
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

---

## Implemented API Endpoints

- `GET /health` → 200 `"healthy"`
- `POST /api/auth/register` → 201 (UserResponse) · 409 duplicate email · 400 validation (invalid email / password < 8 chars)

---

## Known Deviations from Original Plan

- **Solution file is `TicketingSystem.slnx`**, not `TicketingSystem.sln` as shown in CLAUDE.md/MODULES.md — the new SDK-generated format. Backend Dockerfile references the `.csproj` directly, so this doesn't affect the Docker build.
- **Angular is v21, Material/CDK v22** (installed with `--legacy-peer-deps`). CLAUDE.md only says "latest", so not a true conflict — recorded for clarity.

---

## Known Issues / TODOs

- *(none currently)*

*Resolved 2026-07-06: git initialized; legacy `agent.md` deleted (STATUS.md is now sole source of truth); empty `files/` folder and stale `files.zip` removed; `.gitignore` hardened to exclude `.env.local`/`.env.*.local`/`.claude/`.*

---

## Environment / Setup Notes (non-secret only)

- **Run:** `docker compose up --build` from repo root
- **Frontend:** http://localhost:4200
- **Backend:** http://localhost:5000
- **Mailhog UI:** http://localhost:8025
- **DB:** PostgreSQL 16 on port 5432 (internal), credentials in `.env`
- **Auth:** Cookie-based — Angular requests must include `{ withCredentials: true }`
- **Switch SMTP to production:** In `.env`, set `SMTP_HOST=relay1.dataart.com`, `SMTP_PORT=<port>`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_USE_SSL=true`

---

## Reconciliation Log

- **2026-07-06** — First reconciliation. Verified actual disk state against both `agent.md` and the template `STATUS.md`. Confirmed only M0.1 is complete (scaffold + `/health` present); M0.2 not started (no EF/Npgsql packages, no DbContext/migrations). Recorded deviations (`.slnx`, Angular 21/22) and issues (no git, legacy `agent.md`, stale `files/`+`files.zip`). Next check due after ~M2.2.
