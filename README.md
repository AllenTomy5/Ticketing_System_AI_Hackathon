# Ticketing System

A Kanban-style ticket tracker (a lightweight Jira). Users register, verify their
email, then manage **Teams → Epics → Tickets**, collaborate with immutable
**comments**, and move tickets through a 5-state workflow on a drag-and-drop
**Kanban board**.

- **Frontend:** Angular 21 (standalone components, signals), Angular Material + CDK, SCSS
- **Backend:** .NET 8 Web API, EF Core 8 (Npgsql), Argon2id password hashing
- **Database:** PostgreSQL 16
- **Auth:** cookie-based sessions (HttpOnly, `SameSite=Lax`) — not JWT
- **Dev email:** Mailpit (fake SMTP catcher)
- **Everything runs in Docker Compose:** `frontend`, `backend`, `db`, `mailpit`

---

## Quick start

**Prerequisites:** Docker (Docker Desktop or Rancher Desktop) with Compose.

```bash
cp .env.example .env          # defaults work out of the box for local dev
docker compose up --build
```

| Service | URL |
|---|---|
| Frontend (Angular) | http://localhost:4200 |
| Backend API | http://localhost:5000 |
| Mailpit (email inbox) | http://localhost:8025 |
| PostgreSQL | localhost:5432 |

EF Core migrations are applied automatically on backend startup — no manual
migration step. A fresh database starts schema-only (no seed data).

---

## First use — register and sign in

Email is **not** sent to real inboxes in dev; it's captured by Mailpit.

1. Go to http://localhost:4200 → **Create one** (or `/register`). Register with any
   email + a password (8+ chars).
2. Open **Mailpit** at http://localhost:8025, open the *"Verify your email"* message,
   and click the verification link — it lands on the app's verify page.
3. **Sign in** with the same credentials. You're in.

> Shortcut for testing: mark a user verified directly —
> `docker compose exec db psql -U ticketing_user -d ticketing -c "UPDATE \"Users\" SET \"IsEmailVerified\"=true WHERE \"Email\"='you@example.com';"`

Then: create a **Team** → open its **Epics** / **Tickets** / **Board**. On the board,
drag cards between the five columns; filter by type, epic, or title.

---

## Environment variables

All configuration is environment-driven (see `.env.example`). **Never commit `.env`.**

| Variable | Purpose | Dev default |
|---|---|---|
| `POSTGRES_DB` / `POSTGRES_USER` / `POSTGRES_PASSWORD` | Database name / credentials | `ticketing` / `ticketing_user` / `changeme` |
| `BACKEND_DB_CONNECTION` | EF Core connection string | `Host=db;Port=5432;Database=ticketing;Username=ticketing_user;Password=changeme` |
| `SMTP_HOST` / `SMTP_PORT` | SMTP server | `mailpit` / `1025` |
| `SMTP_FROM` | From address on outgoing mail | `noreply@ticketing.local` |
| `SMTP_USERNAME` / `SMTP_PASSWORD` | SMTP auth (empty = no auth) | *(empty)* |
| `SMTP_USE_SSL` | Use implicit SSL for SMTP | `false` |
| `COOKIE_DOMAIN` | Session cookie scope | `localhost` |
| `APP_BASE_URL` | Frontend base URL used in verification email links | `http://localhost:4200` |

### Switching SMTP to production (no code changes)

Point the app at the real relay by editing `.env` only:

```env
SMTP_HOST=relay1.dataart.com
SMTP_PORT=<port>
SMTP_USE_SSL=true
# SMTP_USERNAME / SMTP_PASSWORD stay EMPTY:
# relay1 requires no authentication when every recipient is an @dataart.com address.
```

`EmailService` skips authentication whenever `SMTP_USERNAME` is empty, so the same
code works for Mailpit (dev) and relay1 (prod).

---

## Running the tests

**Backend (xUnit):**
```bash
cd backend
dotnet test
```
Covers the epic-team constraint (a ticket's epic must belong to the ticket's team →
400) and the `ModifiedAt` field-compare rule (a no-op PUT does not advance it; a real
change does).

**Frontend (Vitest via Angular):**
```bash
cd frontend
npm install      # first time only
npm test
```
Covers `LoginComponent` error handling (401 → "Invalid email or password.", 403 →
verify-email prompt).

---

## API overview

All endpoints require the session cookie except `register`, `login`, `verify-email`,
`resend-verification`, and `/health`.

- **Auth:** `POST /api/auth/register`, `GET /api/auth/verify-email?token=`,
  `POST /api/auth/resend-verification`, `POST /api/auth/login`,
  `POST /api/auth/logout`, `GET /api/auth/me`
- **Teams:** `GET/POST /api/teams`, `GET/PUT/DELETE /api/teams/{id}`
- **Epics** (team-scoped): `GET/POST /api/teams/{teamId}/epics`,
  `GET/PUT/DELETE /api/teams/{teamId}/epics/{id}`
- **Tickets:** `GET /api/tickets?teamId=&epicId=&state=&type=`,
  `GET/POST /api/tickets`, `GET/PUT/DELETE /api/tickets/{id}`,
  `PATCH /api/tickets/{id}/state` (board drag-and-drop)
- **Comments** (immutable): `GET/POST /api/tickets/{ticketId}/comments`

Key rules: team/epic deletes return **409** while dependents exist; comments are
immutable and **cascade-delete** with their ticket; adding a comment does **not**
change the ticket's `ModifiedAt`; ticket `Type` is `Bug|Task|Story` and `State` is
`Backlog|Todo|InProgress|InReview|Done`.

---

## Project structure

```
backend/
  TicketingSystem.Api/      # .NET 8 Web API (Controllers, Models, DTOs, Services, Data/Migrations)
  TicketingSystem.Tests/    # xUnit tests
frontend/
  src/app/                  # Angular: core/ auth/ teams/ epics/ tickets/ board/ shared/
docker-compose.yml          # frontend, backend, db, mailpit
```

## Project docs

- `CLAUDE.md` — project context, architecture decisions, conventions
- `MODULES.md` — the 18-module build plan with acceptance criteria
- `STATUS.md` — live progress tracker and codebase map
- `DECISIONS.md` — log of implementation decisions
