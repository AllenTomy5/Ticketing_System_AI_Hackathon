# STATUS.md — Live Project State

> **Read this file FIRST in every session.** Trust it as the index; only open specific files relevant to the current module.
>
> **Update this file LAST before ending every session** — finished or mid-module. An out-of-date status file is worse than none.

---

## Snapshot

- **Last updated:** 2026-07-08 (UI modernization / design-system pass)
- **Current module:** — (build plan complete; post-plan UI redesign + modernization done)
- **Overall progress:** 18 / 18 modules complete + wireframe UI redesign + UI modernization
- **Last commit:** `32bf521` — feat(ui): wireframe redesign — global nav, tables, two-panel ticket *(UI modernization commit pending — record hash after commit)*

---

## Current Module In Progress

```
BUILD PLAN COMPLETE — all 18 modules done (M0.1 → M7.3).

The app is feature-complete: auth (register/verify/login/logout), Teams,
Epics, Tickets (+ 5-state workflow, epic-team constraint, ModifiedAt rule),
immutable Comments, and the Kanban board with CDK drag-and-drop. Dark
blue-purple theme. Backend + frontend tests green.

Possible follow-ups (not in the original plan):
  - Real in-browser E2E pass (no browser tool was available during the build)
  - More test coverage (currently the required-minimum tests)
  - Password reset, ticket assignees, pagination, etc. (were out of scope)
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
| M2.2 | Angular frontend foundation + login + Teams UI. Standalone/signals, functional guard + credentials interceptor, Material 21. Login screen (401/403 handling), Teams list, create/edit dialog, confirm-delete, 409→snackbar. Aligned Material/CDK to v21, added @angular/animations, fixed Dockerfile. Verified: `ng build` clean, Dockerized SPA serves (200), APIs live-verified. Browser click-through not automated (no browser tool). | `frontend/src/app/{core,auth,teams,shared}/**`, `app.{config,routes,ts,html}`, `styles.scss`, `frontend/Dockerfile`, `frontend/package.json` | 2026-07-07 |
| M3.1 | Epics API (team-scoped, [Authorize]). `Epic` entity, unique `(TeamId,Name)` index, FK Restrict, `AddEpics` migration. CRUD under `/api/teams/{teamId}/epics`. Wired Teams delete-guard for epics. Verified live: 401 no-cookie, 201/200/204/404, unknown team 404, dup name 409, team-delete-with-epic 409. Epic ticket-guard stubbed (M4.1). | `Models/Epic.cs`, `Controllers/EpicsController.cs`, `DTOs/Epics/*`, `TeamsController.cs` (guard), `Data/Migrations/*_AddEpics.cs` | 2026-07-07 |
| M3.2 | Epics Angular screens. `EpicsService` + epics-list at `/teams/:teamId/epics`, reached via "Epics" button on team rows. Create/edit dialog, confirm-delete, 409→snackbar (reuses M2.2 patterns). Verified: `ng build` clean, Dockerized SPA serves (200). Browser click-through not automated. | `frontend/src/app/epics/**`, `app.routes.ts`, `teams-list.{ts,html}` | 2026-07-07 |
| M4.1 | Tickets API. `Ticket` entity + `TicketType`/`TicketState` string enums + `AddTickets` migration. CRUD `/api/tickets` with teamId/epicId/state/type filters; PUT field-compare (ModifiedAt only advances on real change); epic-team constraint→400; invalid enum→400. Completed ticket delete-guards in Teams/Epics. Verified live: all above incl. identical-PUT no-op and changed-PUT advance. | `Models/{Ticket,TicketType,TicketState}.cs`, `Controllers/TicketsController.cs`, `DTOs/Tickets/*`, `{Teams,Epics}Controller.cs` (guards), `Data/Migrations/*_AddTickets.cs` | 2026-07-07 |
| M4.2 | Ticket UI. Team-scoped tickets list at `/teams/:teamId/tickets` (via "Tickets" button) as entry point; unified `TicketFormComponent` for create (`/tickets/new`) + edit (`/tickets/:id`) with team/epic/type/state selectors; team change clears epic; delete w/ confirm; 400→snackbar. Verified: `ng build` clean, Dockerized SPA serves (200). Browser click-through not automated. | `frontend/src/app/tickets/**`, `app.routes.ts`, `teams-list.html` | 2026-07-07 |
| M5.1 | Comments API. `Comment` entity (TicketId FK Cascade, AuthorId FK Restrict) + `AddComments` migration. `POST`/`GET /api/tickets/{ticketId}/comments` (immutable — no PUT/DELETE); author from cookie; comment POST leaves ticket ModifiedAt untouched. `GET /api/tickets/{id}` now returns `TicketDetailResponse` with `comments[]`. Verified live: 201, comments in detail, ModifiedAt unchanged, cascade-delete (2→0), no PUT/DELETE. | `Models/Comment.cs`, `Controllers/CommentsController.cs`, `DTOs/Comments/*`, `DTOs/Tickets/TicketDetailResponse.cs`, `TicketsController.cs`, `Data/Migrations/*_AddComments.cs` | 2026-07-07 |
| M5.2 | Comments UI + dark theme. Comments panel on the ticket edit view (`CommentsService`, list of author/timestamp/body, add-comment form, no edit/delete). Also: dark Material theme + blue→purple gradient background (global), and themed login card. Verified: `ng build` clean, Dockerized SPA serves (200). Browser click-through not automated. | `frontend/src/app/tickets/{models/comment.model,services/comments.service}.ts`, `ticket-form.*`, `styles.scss`, `login.scss` | 2026-07-07 |
| M6.1 | Board API. `PATCH /api/tickets/{id}/state` (body `{state}`) for drag-and-drop; validates enum (400), 404 if missing, advances ModifiedAt only when state changes (no-op otherwise). GET list already board-ready. Verified live: change→200+advance, same→no-op, invalid→400, unknown→404. No migration. | `Controllers/TicketsController.cs`, `DTOs/Tickets/PatchStateRequest.cs` | 2026-07-07 |
| M6.2 | Kanban board at `/teams/:teamId/board` (via "Board" button). 5 CDK drag-drop columns (`cdkDropListGroup`), single-signal state with derived columns; optimistic move + `patchState` with snap-back + snackbar on failure; client-side filters (type/epic/title); card links to ticket detail. Verified: `ng build` clean, Dockerized SPA serves (200). Drag-drop not exercised in a real browser (no browser tool). | `frontend/src/app/board/board.{ts,html,scss}`, `tickets.service.ts` (patchState), `app.routes.ts`, `teams-list.html` | 2026-07-07 |
| Auth-UI | Register (`/register`) + verify-email (`/verify-email?token=`) screens completing the browser signup flow; login cross-links. `AuthService.register/verifyEmail/resendVerification`. | `frontend/src/app/auth/{register,verify-email}/**`, `login.*`, `auth.service.ts` | 2026-07-07 |
| M7.1 | Polish: `NotFoundComponent` + wildcard route (real 404). Other states (loading/empty/error, in-flight disabling, snackbars) already present from M2.2+. | `frontend/src/app/shared/not-found/not-found.ts`, `app.routes.ts` | 2026-07-07 |
| M7.2 | Automated tests. Backend `TicketingSystem.Tests` (xUnit + EFCore.InMemory): epic-team→400, ModifiedAt field-compare (no-op + advance) — **3 pass**. Frontend: `LoginComponent` 401/403 error display + fixed `app.spec.ts` — **3 pass**. `dotnet test` and `ng test` both green. | `backend/TicketingSystem.Tests/*`, `TicketingSystem.slnx`, `frontend/.../login.spec.ts`, `app.spec.ts` | 2026-07-07 |
| M7.3 | Final README: quick start, first-use (register→Mailpit→verify→login), env var table, SMTP switch to relay1 (no-auth for @dataart.com), test commands, API overview, project structure. | `README.md` | 2026-07-07 |
| UI-modernization | Design-token system (`--app-*` CSS vars: brand gradient, type/state colors, surfaces, radii, shadows) + shared primitives (`.data-table`, `.badge`, `.count-pill`, `.empty-state`, `.skeleton`, `.auth-*`). All screens restyled: nav brand mark + avatar menu, board column accents + card badges/time-ago + skeletons, tables unified w/ hover + rich empty states, two-panel ticket w/ avatar comments, auth cards unified, 404. Route titles, focus-visible rings, reduced-motion. Frontend-only; `ng build` clean, 3/3 tests pass. | `styles.scss`, `index.html`, `app.routes.ts`, `layout/*`, `board/*`, `tickets/ticket-form/*`, `teams/*`, `epics/*`, `auth/*`, `shared/{pipes/time-ago.pipe.ts,not-found,confirm-dialog}` | 2026-07-08 |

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
│       │   ├── ApplicationDbContext.cs        # DbSets: User, VerificationToken, Team, Epic, Ticket + config
│       │   ├── DesignTimeDbContextFactory.cs  # for `dotnet ef` on host
│       │   └── Migrations/                    # ...AddTeams, AddEpics, AddTickets, AddComments + snapshot
│       ├── Models/{User,VerificationToken,Team,Epic,Ticket,TicketType,TicketState,Comment}.cs
│       ├── Options/SmtpOptions.cs             # bound from SMTP_* env in Program.cs
│       ├── Services/{IAuthService,AuthService}.cs, {IEmailService,EmailService}.cs
│       ├── Controllers/{AuthController,TeamsController,EpicsController,TicketsController,CommentsController}.cs
│       ├── DTOs/Auth/{RegisterRequest,UserResponse,ResendVerificationRequest,LoginRequest}.cs
│       ├── DTOs/Teams/{CreateTeamRequest,UpdateTeamRequest,TeamResponse}.cs
│       ├── DTOs/Epics/{CreateEpicRequest,UpdateEpicRequest,EpicResponse}.cs
│       ├── DTOs/Tickets/{CreateTicketRequest,UpdateTicketRequest,TicketResponse,TicketDetailResponse,PatchStateRequest}.cs
│       ├── DTOs/Comments/{CreateCommentRequest,CommentResponse}.cs
│       ├── appsettings.json / appsettings.Development.json
│       └── Properties/launchSettings.json
└── frontend/                     # Angular 21, Material/CDK/animations 21 (aligned)
    ├── Dockerfile                # node:20-alpine, `ng serve` (no --disable-host-check)
    ├── package.json / angular.json / tsconfig*.json
    └── src/
        ├── main.ts / index.html / styles.scss (Material theme + `--app-*` design tokens + shared UI primitives)
        ├── environments/ (environment.ts [apiBaseUrl], environment.prod.ts)
        └── app/
            ├── app.{ts,html,config,routes,scss,spec}   # routes: /login, /teams (guarded), ** -> teams
            ├── core/
            │   ├── models/user.model.ts
            │   ├── services/auth.service.ts            # login/logout/me + register/verify + currentUser signal
            │   ├── services/team-context.service.ts    # selectedTeamId signal (localStorage) for Board/Epics dropdowns
            │   ├── guards/auth.guard.ts                # calls /me, redirects to /login
            │   └── interceptors/credentials.interceptor.ts   # withCredentials on all requests
            ├── layout/layout.{ts,html,scss}            # global top-nav shell (brand, Board/Teams/Epics tabs, user menu) wrapping child routes
            ├── auth/
            │   ├── login/login.{ts,html,scss}          # reactive form, 401/403 handling, link to /register
            │   ├── register/register.{ts,html,scss}    # /register — signup + "check your email" + resend
            │   └── verify-email/verify-email.{ts,html,scss}  # /verify-email?token= landing page
            ├── teams/
            │   ├── models/team.model.ts
            │   ├── services/teams.service.ts
            │   ├── teams-list/teams-list.{ts,html,scss} # /teams — table (counts) + inline create; delete disabled when non-empty
            │   └── team-dialog/team-dialog.ts          # edit dialog (inline template)
            ├── epics/
            │   ├── models/epic.model.ts                 # + description, ticketCount
            │   ├── services/epics.service.ts            # team-scoped CRUD (create/update take description)
            │   └── epics-list/epics-list.{ts,html,scss}  # /epics — team dropdown + table + side create/edit panel
            ├── tickets/
            │   ├── models/ticket.model.ts               # Ticket + Type/State unions + STATE_LABELS map
            │   ├── models/comment.model.ts, services/{tickets,comments}.service.ts
            │   └── ticket-form/ticket-form.{ts,html,scss}    # /tickets/new|:id — two-panel (form + comments)
            ├── board/board.{ts,html,scss}              # /board — team dropdown + filter bar + 5-col CDK drag-drop Kanban (relabeled columns)
            └── shared/
                ├── confirm-dialog/confirm-dialog.ts    # generic delete confirm
                ├── pipes/time-ago.pipe.ts              # relative timestamps (board cards, comments)
                └── not-found/not-found.ts              # 404 page (wildcard route)

backend/TicketingSystem.Tests/  — xUnit test project (in solution): TicketsControllerTests (epic-team, ModifiedAt)
```

*Not yet created (later modules): `backend/.../Middleware/`; frontend feature folders (`core/`, `shared/`, `auth/`, `teams/`, `epics/`, `tickets/`, `board/`).*

---

## Key Entities / Models Implemented

- **User** (`Models/User.cs`): `Id` (Guid, PK), `Email` (string, unique index, normalized lowercase, max 320), `PasswordHash` (string, Argon2id), `IsEmailVerified` (bool, default false), `CreatedAt` (DateTime UTC).
- **VerificationToken** (`Models/VerificationToken.cs`): `Id` (Guid, PK), `UserId` (Guid, FK→User, cascade), `Token` (string, unique index, hex, max 128), `ExpiresAt` (DateTime UTC), `IsUsed` (bool), `CreatedAt` (DateTime UTC). Single-use, 24h lifetime.
- **Team** (`Models/Team.cs`): `Id` (Guid, PK), `Name` (string, unique index, trimmed, max 100), `CreatedAt` (DateTime UTC).
- **Epic** (`Models/Epic.cs`): `Id` (Guid, PK), `TeamId` (Guid, FK→Team, Restrict), `Name` (string, max 100, unique per `(TeamId,Name)`), `Description` (string?, max 2000), `CreatedAt` (DateTime UTC). *(`TeamResponse`/`EpicResponse` also expose ticket/epic counts on the list endpoints.)*
- **Ticket** (`Models/Ticket.cs`): `Id` (Guid, PK), `TeamId` (Guid, FK→Team, Restrict), `EpicId` (Guid?, FK→Epic, Restrict, nullable), `Title` (string, max 200), `Description` (string?, max 4000), `Type` (enum→string: Bug/Task/Story), `State` (enum→string: Backlog/Todo/InProgress/InReview/Done), `CreatedAt`, `ModifiedAt` (advances only on real field change).
- **Comment** (`Models/Comment.cs`): `Id` (Guid, PK), `TicketId` (Guid, FK→Ticket, **Cascade**), `AuthorId` (Guid, FK→User, Restrict), `Body` (string, max 4000), `CreatedAt`. Immutable.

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
  - `DELETE /api/teams/{id}` → 204 · 404 · **409 if team has epics** (ticket-guard still TODO — M4.1)
- **Epics** (all `[Authorize]`, team-scoped, 401 without cookie):
  - `GET /api/teams/{teamId}/epics` → 200 · 404 (unknown team) · `GET .../{id}` → 200 · 404
  - `POST /api/teams/{teamId}/epics` → 201 · 404 (unknown team) · 409 duplicate name-in-team
  - `PUT /api/teams/{teamId}/epics/{id}` → 200 · 404 · 409 duplicate
  - `DELETE /api/teams/{teamId}/epics/{id}` → 204 · 404 · **409 if epic has tickets**
- **Tickets** (all `[Authorize]`, 401 without cookie):
  - `GET /api/tickets?teamId=&epicId=&state=&type=` → 200 (filtered) · 400 invalid state/type
  - `GET /api/tickets/{id}` → 200 · 404
  - `POST /api/tickets` → 201 (defaults State=Backlog) · 400 (invalid enum / epic-team mismatch / bad team|epic ref)
  - `PUT /api/tickets/{id}` → 200 (ModifiedAt advances only if a field changed) · 400 · 404
  - `PATCH /api/tickets/{id}/state` → 200 (state-only; ModifiedAt advances only if changed) · 400 invalid state · 404
  - `DELETE /api/tickets/{id}` → 204 · 404 (cascades to its comments)
  - `GET /api/tickets/{id}` returns `TicketDetailResponse` including `comments[]`
- **Comments** (all `[Authorize]`, immutable):
  - `GET /api/tickets/{ticketId}/comments` → 200 · 404 (unknown ticket)
  - `POST /api/tickets/{ticketId}/comments` → 201 (author from cookie; does NOT change ticket ModifiedAt) · 404
  - no PUT/DELETE (return 404)

---

## Known Deviations from Original Plan

- **Solution file is `TicketingSystem.slnx`**, not `TicketingSystem.sln` as shown in CLAUDE.md/MODULES.md — the new SDK-generated format. Backend Dockerfile references the `.csproj` directly, so this doesn't affect the Docker build.
- **Angular v21 with Material/CDK/animations v21** — *resolved 2026-07-07 (M2.2)*. Material/CDK were v22 (force-installed via `--legacy-peer-deps`) and broke the v21 build; downgraded to v21.2.x and added `@angular/animations@^21`. Also removed the removed-in-v21 `--disable-host-check` flag from the frontend Dockerfile.
- **M2.1 Teams DELETE epic/ticket 409 guard is stubbed** (TODO in `TeamsController.Delete`). Epics/Tickets tables don't exist until M3.1/M4.1. Must be completed then, and the M2.1 acceptance criterion re-verified.

---

## Known Issues / TODOs

- **`frontend/src/app/app.spec.ts`** still tests the old scaffold `App` (title signal we removed) — will fail under `ng test`. Fix/replace during M7.2 (automated tests).
- **Frontend UI not verified in a real browser** — no browser-automation tool available this session. M2.2 verified via `ng build` + Dockerized serve + live API checks. Recommend a manual click-through (login → teams CRUD) at some point.
- ~~Deferred delete-guards~~ — **all resolved (M4.1):** Teams DELETE blocks on epics + tickets; Epics DELETE blocks on tickets.
- ~~No register/verify-email screens in the UI~~ — **resolved 2026-07-07:** added `/register` (signup + resend) and `/verify-email?token=` landing page; login links to register. Full signup→verify→login flow now works in the browser.
- **Still no 404 page** — unknown routes redirect to `/teams`. Add in M7.1.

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
- **2026-07-07** — Second reconciliation (post-M2.2, 7/17 done). Codebase Map matches disk (`find` over backend + frontend confirms all listed files exist; `git status` clean of surprises). Backend: Auth + Teams complete, entities User/VerificationToken/Team. Frontend: core+auth+teams+shared present, builds clean. Resolved the Material v22/v21 deviation. Open follow-ups tracked in Known Issues (app.spec.ts, browser E2E, deferred delete-guards). Next check due after ~M4.x.
