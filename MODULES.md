# MODULES.md — Build Plan

Static plan. Only changes if the *plan itself* changes — not as work progresses. Progress lives in `STATUS.md`.

Each module: one clear goal, ~1 developer-day, explicit dependencies, files touched, checkable acceptance criteria.

---

## Phase 0 — Scaffold

### M0.1 — Repo structure, Docker Compose, and service scaffolding
- **Depends on:** nothing
- **Scope:** Create the full project scaffold. All four containers (frontend, backend, db, mailhog) start cleanly via `docker compose up --build`. No application logic yet — only confirmed inter-service connectivity and a health endpoint.
- **Files:** `docker-compose.yml`, `.env.example`, `.gitignore`, `README.md` (placeholder), `backend/Dockerfile`, `backend/TicketingSystem.sln`, `backend/TicketingSystem.Api/` (scaffold), `frontend/Dockerfile`, Angular project (scaffolded via `ng new`)
- **Acceptance:**
  - [ ] `docker compose up --build` completes without errors
  - [ ] `GET http://localhost:5000/health` returns 200 `"healthy"`
  - [ ] Angular dev server is accessible at `http://localhost:4200`
  - [ ] Mailhog web UI is accessible at `http://localhost:8025`
- **Status:** [ ]

---

### M0.2 — EF Core setup and migrations infrastructure
- **Depends on:** M0.1
- **Scope:** EF Core connected to PostgreSQL. `ApplicationDbContext` created. Migrations infrastructure in place. On startup, pending migrations are auto-applied. A fresh database results in schema-only (zero rows).
- **Files:** `backend/TicketingSystem.Api/Data/ApplicationDbContext.cs`, `backend/TicketingSystem.Api/Data/Migrations/` (initial migration), updated `Program.cs`
- **Acceptance:**
  - [ ] `dotnet ef migrations add InitialCreate` runs without error
  - [ ] On container restart, migrations auto-apply — no manual `dotnet ef database update` required
  - [ ] A fresh database has zero rows in all tables
  - [ ] `/health` still returns 200 after DB connection is added
- **Status:** [x]

---

## Phase 1 — Auth

### M1.1 — User registration and password hashing
- **Depends on:** M0.2
- **Scope:** `User` entity and migration. POST `/api/auth/register` endpoint. Argon2id password hashing. Email uniqueness enforced. Registration creates user in `Unverified` state.
- **Files:** `backend/Models/User.cs`, `backend/Controllers/AuthController.cs`, `backend/Services/AuthService.cs`, `backend/DTOs/Auth/`, migration for Users table
- **Acceptance:**
  - [ ] POST `/api/auth/register` with valid payload returns 201
  - [ ] Duplicate email returns 409
  - [ ] Password is stored as Argon2id hash — never plaintext
  - [ ] New user has `IsEmailVerified = false`
- **Status:** [x]

---

### M1.2 — Email verification flow
- **Depends on:** M1.1
- **Scope:** Verification token entity and migration. POST `/api/auth/register` sends verification email via Mailhog. GET `/api/auth/verify-email?token=...` validates and activates account. POST `/api/auth/resend-verification` invalidates old tokens and sends a new one. Tokens expire after 24h and are single-use.
- **Files:** `backend/Models/VerificationToken.cs`, `backend/Services/EmailService.cs`, updated `AuthController.cs`, migration for VerificationTokens table
- **Acceptance:**
  - [ ] Registration triggers an email visible in Mailpit at `localhost:8025`
  - [ ] Clicking the verify link sets `IsEmailVerified = true`
  - [ ] Using the same token a second time returns 400
  - [ ] An expired token (>24h) returns 400
  - [ ] Resend invalidates previous tokens and sends a new one
- **Status:** [x]

---

### M1.3 — Login, logout, and session cookie
- **Depends on:** M1.2
- **Scope:** POST `/api/auth/login` authenticates and sets HttpOnly session cookie. POST `/api/auth/logout` clears it. GET `/api/auth/me` returns current user info (requires auth). Unverified users cannot log in.
- **Files:** Updated `AuthController.cs`, `Program.cs` (cookie/session middleware), `backend/DTOs/Auth/LoginDto.cs`
- **Acceptance:**
  - [ ] Login with valid verified credentials sets a cookie and returns 200 with user info
  - [ ] Login with unverified account returns 403
  - [ ] Login with wrong password returns 401
  - [ ] Logout clears the cookie
  - [ ] `GET /api/auth/me` returns user info when authenticated, 401 when not
- **Status:** [x]

---

## Phase 2 — Teams

### M2.1 — Teams API
- **Depends on:** M1.3
- **Scope:** `Team` entity and migration. Full CRUD: GET `/api/teams`, POST `/api/teams`, PUT `/api/teams/{id}`, DELETE `/api/teams/{id}`. Delete blocked with 409 if team has epics or tickets.
- **Files:** `backend/Models/Team.cs`, `backend/Controllers/TeamsController.cs`, `backend/DTOs/Teams/`, migration for Teams table
- **Acceptance:**
  - [ ] All CRUD endpoints return correct status codes
  - [ ] All endpoints require authentication (401 if no cookie)
  - [ ] DELETE with existing epics/tickets returns 409 with descriptive message
  - [ ] Team name must be unique — duplicate returns 409
- **Status:** [x] *(delete-guard for epics/tickets stubbed as TODO — completes in M3.1/M4.1)*

---

### M2.2 — Teams Angular screens
- **Depends on:** M2.1
- **Scope:** Teams list page. Create/edit team dialog. Delete with confirmation and error display on 409. Route guard (must be logged in).
- **Files:** `frontend/src/app/teams/` (component, service, module/routes), `frontend/src/app/core/auth.guard.ts`
- **Acceptance:**
  - [ ] Teams list loads and displays all teams
  - [ ] Create team dialog submits and refreshes list
  - [ ] Edit dialog pre-fills current name
  - [ ] Delete shows confirmation; 409 error shows a readable message (not a browser alert)
  - [ ] Unauthenticated user is redirected to login
- **Status:** [x] *(login screen added to scope; full build passes + Dockerized SPA serves + underlying APIs live-verified. Browser click-through not automated — no browser tool available.)*

---

## Phase 3 — Epics

### M3.1 — Epics API
- **Depends on:** M2.1
- **Scope:** `Epic` entity and migration. Full CRUD scoped to a team: GET `/api/teams/{teamId}/epics`, POST, PUT, DELETE. Delete blocked with 409 if epic has tickets.
- **Files:** `backend/Models/Epic.cs`, `backend/Controllers/EpicsController.cs`, `backend/DTOs/Epics/`, migration for Epics table
- **Acceptance:**
  - [ ] All CRUD endpoints return correct status codes
  - [ ] Epics are scoped to their team (can't GET epics from another team's route)
  - [ ] DELETE with existing tickets returns 409
  - [ ] Epic name unique within a team — duplicate returns 409
- **Status:** [x] *(ticket delete-guard stubbed — completes in M4.1; Teams→epics delete-guard now wired)*

---

### M3.2 — Epics Angular screens
- **Depends on:** M3.1
- **Scope:** Epics list page (team-scoped). Create/edit epic dialog. Delete with 409 error handling.
- **Files:** `frontend/src/app/epics/`
- **Acceptance:**
  - [ ] Epic list shows only epics for the selected team
  - [ ] Create/edit/delete work correctly
  - [ ] 409 on delete displays a readable error
- **Status:** [x] *(build clean + Dockerized SPA serves; browser click-through not automated — no browser tool)*

---

## Phase 4 — Tickets

### M4.1 — Tickets API
- **Depends on:** M3.1
- **Scope:** `Ticket` entity and migration. Full CRUD: GET `/api/tickets` (filter by team, epic, state, type), GET `/api/tickets/{id}`, POST, PUT, DELETE. PUT enforces `modified_at` field-compare logic. Epic-team constraint enforced. 5-state workflow: `Backlog → Todo → InProgress → InReview → Done`.
- **Files:** `backend/Models/Ticket.cs`, `backend/Controllers/TicketsController.cs`, `backend/DTOs/Tickets/`, migration for Tickets table
- **Acceptance:**
  - [ ] CRUD endpoints return correct status codes
  - [ ] PUT with identical field values does NOT update `ModifiedAt`
  - [ ] PUT with changed fields DOES update `ModifiedAt`
  - [ ] Ticket with epic from different team returns 400
  - [ ] GET supports filtering by `teamId`, `epicId`, `state`, `type`
  - [ ] Invalid state/type values return 400
- **Status:** [x] *(all verified live; ticket delete-guards for Teams & Epics now wired)*

---

### M4.2 — Ticket detail and edit Angular screen
- **Depends on:** M4.1
- **Scope:** Ticket detail page showing all fields. Inline edit form. Ticket type badge. State selector. Epic selector (clears on team change).
- **Files:** `frontend/src/app/tickets/`
- **Acceptance:**
  - [ ] Ticket detail page loads all fields correctly
  - [ ] Editing and saving updates the ticket
  - [ ] Changing the team clears the epic dropdown
  - [ ] Unsupported state transitions are not offered in the UI
- **Status:** [x] *(added a team-scoped tickets list as the entry point; state selector offers only the 5 valid states. Build clean + serves; browser click-through not automated.)*

---

## Phase 5 — Comments

### M5.1 — Comments API
- **Depends on:** M4.1
- **Scope:** `Comment` entity and migration. POST `/api/tickets/{ticketId}/comments`. GET comments (returned as part of ticket detail). Comments are immutable — no edit or delete endpoints. Adding a comment does NOT update ticket's `ModifiedAt`.
- **Files:** `backend/Models/Comment.cs`, `backend/Controllers/CommentsController.cs`, `backend/DTOs/Comments/`, migration for Comments table
- **Acceptance:**
  - [ ] POST creates a comment and returns 201
  - [ ] GET ticket detail includes comments array
  - [ ] Adding a comment does not change ticket's `ModifiedAt`
  - [ ] No PUT or DELETE endpoints exist for comments
- **Status:** [x] *(all verified live incl. cascade-delete with ticket; PUT/DELETE return 404 — no such endpoints)*

---

### M5.2 — Comments Angular component
- **Depends on:** M5.1, M4.2
- **Scope:** Comments section on ticket detail page. Add comment form. Display comment list (author, timestamp, body). No edit/delete UI.
- **Files:** Updated `frontend/src/app/tickets/ticket-detail/`
- **Acceptance:**
  - [ ] Comments load and display on ticket detail
  - [ ] New comment form submits and refreshes list
  - [ ] No edit/delete buttons exist
- **Status:** [x] *(comments panel on ticket edit view; add-comment form; no edit/delete UI. Build clean + serves; browser click-through not automated.)*

---

## Phase 6 — Kanban Board

### M6.1 — Board API support
- **Depends on:** M4.1
- **Scope:** Ensure GET `/api/tickets` returns all fields needed for board cards and supports filtering by `teamId`. PATCH `/api/tickets/{id}/state` endpoint for fast state-only updates from drag-and-drop.
- **Files:** Updated `TicketsController.cs`
- **Acceptance:**
  - [ ] GET `/api/tickets?teamId=X` returns all tickets for a team across all states
  - [ ] PATCH `/api/tickets/{id}/state` updates state and returns 200
  - [ ] Invalid state value returns 400
- **Status:** [x] *(PATCH /api/tickets/{id}/state added; no-op ModifiedAt when unchanged; verified 200/400/404)*

---

### M6.2 — Kanban board Angular screen
- **Depends on:** M6.1
- **Scope:** Board view with 5 columns (one per state). Angular CDK drag-and-drop between columns. On drop: optimistic UI update + PATCH call. On PATCH failure: snap card back to original column. Filter by type, epic, and title search.
- **Files:** `frontend/src/app/board/`
- **Acceptance:**
  - [ ] Board loads with 5 columns and correct cards in each
  - [ ] Dragging a card to a new column persists the state change via PATCH
  - [ ] On API failure, card snaps back and an error message is shown
  - [ ] Filters (type, epic, title) narrow visible cards without reloading the board
- **Status:** [x] *(5-column CDK board, optimistic move + PATCH with snap-back, client-side filters. Build clean + serves; drag-drop not exercised in a real browser — no browser tool.)*

---

## Phase 7 — Polish and Tests

### M7.1 — Loading, empty, and error states
- **Depends on:** M6.2
- **Scope:** Audit all screens for missing states. Add: loading spinners while data fetches, empty state messages when lists are empty, error banners/snackbars for API failures. Disable submit buttons while requests are in-flight (prevent double-submit). Add 404 page.
- **Files:** Across all feature modules; `frontend/src/app/shared/`
- **Acceptance:**
  - [ ] Every list view shows a spinner while loading
  - [ ] Every list view shows an empty state message when there are no items
  - [ ] API errors show a user-readable snackbar or inline message (not browser alert)
  - [ ] Submit buttons are disabled during in-flight requests
  - [ ] Unknown routes show a 404 page
- **Status:** [x] *(NotFoundComponent + wildcard route added; loading/empty/error states and in-flight button disabling already present from M2.2+.)*

---

### M7.2 — Automated tests
- **Depends on:** M7.1
- **Scope:** At minimum: one backend xUnit test for the epic-team constraint, one backend xUnit test for `modified_at` field-compare logic, one Angular component test for `LoginComponent` (401 error display). Optional: one Cypress/Playwright E2E test if setup is straightforward.
- **Files:** `backend/TicketingSystem.Tests/` (new project), updated solution file, Angular `*.spec.ts` files
- **Acceptance:**
  - [ ] `dotnet test` passes from `/backend`
  - [ ] `ng test` passes from `/frontend`
  - [ ] Epic-team constraint test covers the 400 rejection case
  - [ ] `modified_at` test covers the "identical values → no change" case
  - [ ] Login component test covers the 401 error display case
- **Status:** [ ]

---

### M7.3 — README and SMTP switching docs
- **Depends on:** M7.2
- **Scope:** Final README with: quick start (`docker compose up --build`), environment variable reference, instructions for switching SMTP from Mailhog to `relay1.dataart.com`, how to run tests, architecture overview.
- **Files:** `README.md`
- **Acceptance:**
  - [ ] A developer with no prior context can run the app from the README alone
  - [ ] SMTP switching instructions are clear and require only `.env` changes
  - [ ] Test run commands are documented
- **Status:** [x] *(full README: quick start, first-use flow, env var table, SMTP switch, test commands, API overview, structure)*

---

## Summary

18 modules across 7 phases. *(An earlier version of this line said "17" — the critical path below lists 18; corrected 2026-07-07.)*

Critical path: M0.1 → M0.2 → M1.1 → M1.2 → M1.3 → M2.1 → M2.2 → M3.1 → M3.2 → M4.1 → M4.2 → M5.1 → M5.2 → M6.1 → M6.2 → M7.1 → M7.2 → M7.3
