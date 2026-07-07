# CLAUDE.md — Project Context for Claude Code

This file is read automatically at the start of every session. It exists so you don't have to re-explain the project each time.

---

## What this project is

A Kanban-style ticket tracker (lightweight Jira). Angular SPA frontend, .NET 8 Web API backend, PostgreSQL 16 database, all containerized with Docker Compose. Users register, verify their email, then manage Teams, Epics, and Tickets. Tickets move through a 5-state workflow on a drag-and-drop Kanban board. Comments are immutable. This is a hackathon/learning project.

---

## Tech stack

- **Frontend:** Angular (latest), Angular Material, Angular CDK (drag-and-drop), SCSS
- **Backend:** .NET 8 Web API, EF Core 8 with Npgsql, Argon2id password hashing (Isopoh.Cryptography.Argon2)
- **Database:** PostgreSQL 16
- **SMTP (dev):** Mailpit (fake SMTP catcher, web UI at localhost:8025) — replaces Mailhog (unmaintained)
- **Containerization:** Docker Compose — four services: `frontend`, `backend`, `db`, `mailpit`
- **Auth:** Cookie-based sessions (HttpOnly, SameSite=Lax)
- **CORS:** Explicitly configured on backend to allow `http://localhost:4200` with credentials

---

## Architecture decisions (do not relitigate without flagging to the user)

1. **Cookie auth, not JWT.** HttpOnly cookies were chosen over bearer tokens. Do not switch to JWT.
2. **Explicit CORS, not nginx proxy.** The Angular dev server runs on :4200 and the backend on :5000. CORS is configured on the .NET side with `.AllowCredentials()` and an explicit origin. No nginx reverse proxy.
3. **PostgreSQL, not MySQL.** Chosen for explicit alignment with the requirements doc.
4. **Mailpit for dev SMTP** (superseded Mailhog — see DECISIONS.md 2026-07-06). All email config is env-var driven. Switching to `relay1.dataart.com` for production requires only `.env` changes — no code changes. `relay1` needs **no credentials** when all recipients are `@dataart.com`.
5. **EF Core migrations, auto-applied on startup.** `context.Database.MigrateAsync()` is called in `Program.cs` startup. Never seed data — a fresh DB must have zero rows after migrations.
6. **Soft-ish deletes via guard, not hard delete.** Teams and Epics return HTTP 409 if tickets/epics exist referencing them. Comments cascade-delete with their ticket. Never hard-delete Users.
7. **`modified_at` field-compare logic.** PUT /tickets must compare field-by-field before updating `ModifiedAt`. Saving with identical values must NOT advance `ModifiedAt`.
8. **Epic-team constraint enforced on backend AND frontend.** A ticket's epic must belong to the same team as the ticket. Backend rejects with 400 if violated. Frontend clears the epic selection when team changes.
9. **No seed data.** Migrations must produce a schema-only database. Zero rows in Users, Teams, Epics, Tickets, Comments on fresh start.
10. **Out of scope (do not pre-build):** Sprints, SSO, roles/permissions, file attachments, real-time updates, custom workflows.

---

## Folder structure (target)

```
/
├── docker-compose.yml
├── .env.example
├── .gitignore
├── README.md
├── CLAUDE.md
├── MODULES.md
├── STATUS.md
├── DECISIONS.md
├── backend/
│   ├── Dockerfile
│   ├── TicketingSystem.sln
│   └── TicketingSystem.Api/
│       ├── TicketingSystem.Api.csproj
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── TeamsController.cs
│       │   ├── EpicsController.cs
│       │   ├── TicketsController.cs
│       │   └── CommentsController.cs
│       ├── Data/
│       │   ├── ApplicationDbContext.cs
│       │   └── Migrations/
│       ├── Models/
│       │   ├── User.cs
│       │   ├── Team.cs
│       │   ├── Epic.cs
│       │   ├── Ticket.cs
│       │   └── Comment.cs
│       ├── DTOs/
│       ├── Services/
│       │   ├── AuthService.cs
│       │   └── EmailService.cs
│       └── Middleware/
└── frontend/
    ├── Dockerfile
    ├── angular.json
    ├── package.json
    └── src/
        ├── app/
        │   ├── core/           (interceptors, guards, services)
        │   ├── shared/         (shared components, pipes)
        │   ├── auth/           (login, register, verify-email screens)
        │   ├── teams/
        │   ├── epics/
        │   ├── tickets/
        │   ├── board/          (Kanban board with CDK drag-drop)
        │   └── app.routes.ts
        └── environments/
```

---

## Conventions

- **Never commit secrets or `.env`.** Only `.env.example` goes in git.
- **Every new DB entity must be reflected in `schema.sql`** (or equivalent schema doc) and in `STATUS.md`'s Key Entities section.
- **Ask the user before adding a new third-party NuGet or npm package** not already in the plan.
- **Angular HTTP calls must always include `{ withCredentials: true }`** — required for cross-origin cookie auth.
- **Controllers use `[Authorize]` attribute** for all endpoints except `/auth/register`, `/auth/login`, `/auth/verify-email`, `/auth/resend-verification`, and `/health`.
- **Verification tokens are single-use.** Mark `IsUsed = true` immediately on success. Resend must invalidate all previous tokens.
- **DTOs for all API contracts** — don't return entity classes directly.
- **EF Core cascade rules:** Comments → cascade delete with ticket. Teams and Epics → Restrict (force 409 guard at controller level).

---

## Session protocol — read this every time

This project is built incrementally across many separate sessions, possibly days apart. Follow this protocol exactly:

**At the start of every session:**
1. Read `STATUS.md` first, in full. It tells you the current module, what's done, what's in progress, and an accurate map of the actual codebase.
2. Do **not** run broad codebase scans (`find`, `grep -r` across the whole repo, reading every file) to get oriented — `STATUS.md` is built to make that unnecessary. Only open specific files relevant to the current module.
3. If `STATUS.md`'s Codebase Map seems stale (conflicts with something you observe), flag it and do a small targeted check (`git status`, a scoped `ls`) rather than a full scan — fix the drift in `STATUS.md` immediately.
4. Check `MODULES.md` for the spec of the current or next module: scope, files, acceptance criteria, dependencies.

**While working:**
- Stay within the scope of the current module. If you discover the module needs to be split or reordered, say so explicitly rather than silently expanding scope.
- If you make an implementation decision not already covered in this file or `requirements.md`, log it in `DECISIONS.md`.

**Before ending every session (mandatory — not optional cleanup):**
1. Update `STATUS.md`:
   - Module finished: move it to the Completed Modules table, clear the in-progress section, set the next module as current.
   - Stopping mid-module: update the in-progress checklist to reflect exactly what's done; write a concrete "next step" so resuming doesn't require rediscovery.
   - Update the Codebase Map if anything changed.
   - Update Known Issues / TODOs if anything was left rough.
   - Update Overall progress count and Last updated date.
2. Log any new decisions in `DECISIONS.md`.
3. Update the checkbox in `MODULES.md` for the finished module.
4. Commit with a descriptive message; note the commit hash in `STATUS.md`'s Last commit field.
5. Every ~5 completed modules, do a reconciliation pass (see `STATUS.md` Reconciliation Log).

---

## Where to look for requirements

- `MODULES.md` — static build plan with module specs and acceptance criteria.
- `STATUS.md` — live authoritative progress tracker. **Read first, update last.**
- `DECISIONS.md` — append-only log of implementation decisions made during the build.
