# DECISIONS.md — Implementation Decisions Log

Append-only. One entry per decision made *during* implementation that isn't already covered in `CLAUDE.md`. Captures smaller calls (package choices, workarounds, naming conventions) so they aren't silently relitigated or forgotten later.

Format: date, decision, brief reasoning, which module it came up in.

---

## Pre-build decisions (locked in during planning — 2026-06-29)

### Cookie-based auth (not JWT)
**Decision:** Use HttpOnly cookie sessions, not JWT bearer tokens.
**Reasoning:** More secure by default (not accessible from JS), simpler to implement correctly for a learning project, no token refresh logic needed.
**Module:** Pre-M0.1 (planning)

---

### Explicit CORS configuration (not nginx reverse proxy)
**Decision:** Configure CORS on the .NET backend (`AllowCredentials`, explicit origin `http://localhost:4200`) rather than adding an nginx container to make services appear same-origin.
**Reasoning:** Keeps the Docker Compose simpler and makes the CORS configuration explicit and educational.
**Module:** Pre-M0.1 (planning)

---

### PostgreSQL over MySQL
**Decision:** Use PostgreSQL 16.
**Reasoning:** The requirements doc references PostgreSQL explicitly. Avoids any friction with evaluators.
**Module:** Pre-M0.1 (planning)

---

### Mailhog for dev SMTP, env-var switchable
**Decision:** Use `mailhog/mailhog` Docker image for local email testing. All SMTP config is environment-variable-driven so switching to `relay1.dataart.com` requires only `.env` changes.
**Reasoning:** Avoids needing real SMTP credentials during development. Clean separation of dev/prod concerns.
**Module:** Pre-M0.1 (planning)

---

### Argon2id for password hashing
**Decision:** Use `Isopoh.Cryptography.Argon2` for Argon2id password hashing.
**Reasoning:** Argon2id is the current OWASP-recommended password hashing algorithm. More appropriate than bcrypt for a new project.
**Module:** Pre-M0.1 (planning)

---

### EF Core migrations auto-applied on startup
**Decision:** Call `context.Database.MigrateAsync()` in `Program.cs` startup, not as a separate CLI step.
**Reasoning:** Makes `docker compose up --build` fully self-contained — no manual migration step needed after container start.
**Module:** Pre-M0.1 (planning)

---

### `modified_at` field-compare logic on PUT /tickets
**Decision:** The PUT endpoint must compare each field individually before deciding to update `ModifiedAt`. Saving with all identical values must not advance `ModifiedAt`.
**Reasoning:** Explicit requirement from the spec. Prevents spurious timestamp updates from no-op saves.
**Module:** Pre-M0.1 (planning)

---

## 2026-07-06 — EF Core 8 packages (not EF Core 10)
**Decision:** Pin `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore.Design` to `8.0.11`, even though the host SDK is .NET 10.
**Reasoning:** The project targets `net8.0` and the backend Docker runtime image is `aspnet:8.0`. EF Core 10 assemblies would not load on the .NET 8 runtime. The .NET 10 SDK/`dotnet-ef` on the host can still build the net8.0 target and generate migrations against the EF 8 packages.
**Module:** M0.2

---

## 2026-07-06 — Design-time DbContext factory
**Decision:** Added `Data/DesignTimeDbContextFactory.cs` implementing `IDesignTimeDbContextFactory<ApplicationDbContext>`, with a localhost fallback connection string.
**Reasoning:** `Program.cs` throws if `BACKEND_DB_CONNECTION` is unset, and that env var only exists inside Docker Compose — not in the host shell. Without the factory, `dotnet ef migrations add` run from the host would fail to construct the context. The factory lets EF tools build the context reliably regardless of shell env. Migrations are model-only, so the placeholder connection string is never used to connect.
**Module:** M0.2

---

## 2026-07-06 — Connection string read from flat env key, not ConnectionStrings section
**Decision:** Read the DB connection string via `builder.Configuration["BACKEND_DB_CONNECTION"]` and fail fast with `InvalidOperationException` if missing.
**Reasoning:** The connection string is supplied as a single flat environment variable (`BACKEND_DB_CONNECTION`) from `.env`/compose, not under a `ConnectionStrings:` section, so `GetConnectionString()` would not find it. Fail-fast surfaces misconfiguration immediately at startup rather than on first DB call.
**Module:** M0.2

---

## 2026-07-06 — User identity: Guid PK, normalized email, Argon2id defaults
**Decision:** `User.Id` is a client-generated `Guid`. Email is stored trimmed + lowercased with a unique index (max length 320). Passwords hashed with Isopoh `Argon2.Hash(password)` (default HybridAddressing = Argon2id, m=65536, t=3, p=1). Registration also catches `DbUpdateException` and re-checks the email to convert a race-condition unique-violation into a clean 409.
**Reasoning:** Guid avoids exposing sequential IDs and needs no DB round-trip. Normalizing email makes uniqueness case-insensitive (verified: `Alice@` vs `alice@` correctly collides). Isopoh defaults match OWASP Argon2id guidance. The catch handles the check-then-insert race without a DB-specific error-code dependency.
**Module:** M1.1

---

## 2026-07-06 — IAuthService abstraction + RegisterResult type
**Decision:** Introduced `IAuthService` (registered scoped) returning a `RegisterResult(bool Succeeded, User?)` record rather than throwing for the duplicate-email case.
**Reasoning:** The interface eases the M7.2 unit tests; a result type keeps "email already taken" as an expected outcome (mapped to 409 in the controller) instead of control-flow-by-exception. Unexpected DB failures still throw.
**Module:** M1.1

---

## 2026-07-06 — Mailpit replaces Mailhog for dev SMTP (supersedes pre-build decision)
**Decision:** Use `axllent/mailpit` as the dev SMTP catcher instead of `mailhog/mailhog`. Same ports (SMTP 1025, UI 8025); compose service renamed `mailhog` → `mailpit`; `SMTP_HOST=mailpit`.
**Reasoning:** User guidance from a recent hackathon — Mailpit is actively maintained and worked better; Mailhog is effectively abandoned. No code change beyond config; MailKit talks to either identically.
**Module:** M1.2 (overrides the "Mailhog for dev SMTP" pre-build decision above)

---

## 2026-07-06 — MailKit for SMTP sending; relay1 needs no auth for @dataart.com
**Decision:** Use `MailKit` (4.16.0) as the SMTP client. `EmailService` skips `Authenticate()` when `SMTP_USERNAME` is empty. Production relay `relay1.dataart.com` requires no credentials when all recipients are `@dataart.com`.
**Reasoning:** MailKit is the maintained, standard .NET SMTP client (System.Net.Mail.SmtpClient is legacy/not-recommended). Pinned to 4.16.0 — earlier versions carry advisory GHSA-9j88-vvj5-vhgr (STARTTLS response injection, CVE-2026-41319), patched in 4.16.0. Skipping auth on empty username supports both Mailpit (dev, no auth) and relay1 (prod, no auth for internal recipients) with only `.env` changes.
**Module:** M1.2

---

## 2026-07-07 — Verification token: hex random, 24h, verify link points at frontend
**Decision:** Tokens are 32 random bytes hex-encoded (64 chars, `RandomNumberGenerator`), single-use, 24h expiry. The emailed link is `{APP_BASE_URL}/verify-email?token=...` (i.e. the **frontend** route, per CLAUDE.md), which will call the backend `GET /api/auth/verify-email`. Resend marks all of a user's unused tokens `IsUsed=true` before issuing a new one. `resend-verification` always returns 200 (even for unknown/verified emails) to avoid user enumeration.
**Reasoning:** Hex avoids URL-encoding issues; crypto RNG is unguessable. Pointing the link at the frontend matches the documented use of APP_BASE_URL; the backend endpoint is independently testable (verified this session via curl using tokens read from Mailpit/DB). Generic resend response prevents leaking which emails are registered.
**Module:** M1.2

---

## 2026-07-07 — Cookie session auth via ASP.NET Core cookie handler
**Decision:** Use the built-in `AddAuthentication().AddCookie` handler (no new package). Cookie `ts_session`, `HttpOnly`, `SameSite=Lax`, `SecurePolicy=SameAsRequest`, 7-day sliding expiry. `OnRedirectToLogin`/`OnRedirectToAccessDenied` are overridden to return 401/403 instead of HTTP redirects (this is an API, not an MVC app). Claims stored: `NameIdentifier` (user id) + `Email`. `/me` is `[Authorize]` and re-fetches the user by id.
**Reasoning:** Matches the locked "cookie auth, not JWT" decision with zero extra dependencies. Returning status codes (not redirects) is what the Angular SPA needs. `SameAsRequest` keeps it working over http on localhost while allowing https in prod. Login returns 401 for both unknown-email and wrong-password (no account enumeration); 403 distinguishes an unverified account.
**Module:** M1.3

---

## 2026-07-07 — Telemetry hook: gzip uploads (local tooling fix)
**Decision:** Patched `.claude/telemetry_tool/send-logs-hook.js` to gzip request bodies (`Content-Encoding: gzip`). Not part of the app; `.claude/` is gitignored.
**Reasoning:** The raw session transcript grew past ~1 MB and the log server rejected it with HTTP 413. Gzip (~5x on JSONL) brings it well under the limit; the server transparently decodes it (verified: probe returned 201, full hook run uploaded=2 failed=0). Recorded here so the change isn't mistaken for app code later.
**Module:** M1.3 (incidental)

---

## 2026-07-07 — Teams: controller-direct DbContext, delete-guard deferred
**Decision:** `TeamsController` uses `ApplicationDbContext` directly (no `TeamService`) — MODULES.md lists no service for M2.1 and the CRUD is trivial. Team names are trimmed and unique (unique index + pre-check + `DbUpdateException` fallback). The DELETE epic/ticket 409 guard is **stubbed with a TODO** because the Epics/Tickets tables don't exist until M3.1/M4.1.
**Reasoning:** Avoids over-engineering simple CRUD; the auth flow keeps its service layer where the logic is non-trivial. The delete-guard cannot be implemented or tested before its dependency tables exist; the TODO in `TeamsController.Delete` and STATUS.md Known Deviations track it so it isn't forgotten.
**Module:** M2.1

---

## 2026-07-07 — Frontend foundation (M2.2): standalone, signals, functional guard/interceptor
**Decision:** Angular standalone components (no NgModules), signals for state, functional `authGuard` (CanActivateFn) and functional `credentialsInterceptor` (applied globally via `withInterceptors`). Auth guard confirms session by calling `/me` (cookie is HttpOnly, unreadable from JS). Login screen added as part of M2.2 (scope expansion approved by user) since an auth guard is meaningless without a way to obtain a session. Material dialogs for create/edit and a shared confirm-dialog for delete; 409s surface as MatSnackBar messages (not browser alerts).
**Reasoning:** Matches Angular 21 idioms and the scaffold's existing style. Global interceptor guarantees `withCredentials` on every request (per CLAUDE.md). Calling `/me` is the only reliable client-side auth check with HttpOnly cookies.
**Module:** M2.2

---

## 2026-07-07 — Align Angular Material/CDK to v21; add @angular/animations; fix Dockerfile
**Decision:** Downgraded `@angular/material` and `@angular/cdk` from v22 to v21.2.x to match Angular core v21, added `@angular/animations@^21` (required by `provideAnimationsAsync`), and removed the removed-in-v21 `--disable-host-check` flag from the frontend Dockerfile `ng serve` command.
**Reasoning:** Material/CDK v22 were force-installed with `--legacy-peer-deps` against Angular 21 core (per original scaffold notes) and their v22 partial-compiled output cannot be linked by the v21 compiler (build error: "Unsupported enum value / minVersion 22.0.0"). Aligning versions is a corrective fix, not a new dependency. `--disable-host-check` no longer exists in the Angular 21 dev server and crashed the container on startup.
**Module:** M2.2

---

## 2026-07-07 — Epics: team-scoped routes, name unique within team, FK Restrict
**Decision:** Epics live under `/api/teams/{teamId}/epics` (team-scoped). Name is unique per team via a composite unique index `(TeamId, Name)`, not globally. Epic→Team FK uses `DeleteBehavior.Restrict` with the 409 guard enforced in the controller (consistent with CLAUDE.md cascade rules). Also completed the M2.1 Teams DELETE guard: a team with epics now returns 409. Ticket-guards (Epic delete, Team delete) remain stubbed until M4.1.
**Reasoning:** Team-scoping matches the spec (can't read another team's epics via the wrong route → 404 on missing team, and GET-by-id requires matching teamId). Per-team name uniqueness lets two teams both have an "Onboarding" epic. Restrict + controller guard gives a clean 409 rather than a DB cascade.
**Module:** M3.1

---

## 2026-07-07 — Epics UI: nested route reached from team rows
**Decision:** Epics screen lives at route `/teams/:teamId/epics`, reached via an "Epics" button on each team row in the teams list. Reuses the M2.2 patterns (Material list, create/edit dialog, shared confirm-dialog, 409→snackbar). `teamId` read from the route param and passed to the team-scoped `EpicsService`.
**Reasoning:** Mirrors the backend's team-scoped routes and keeps navigation obvious without a separate team-detail page. No backend changes needed for M3.2.
**Module:** M3.2

---

## 2026-07-07 — Tickets: string enums, field-compare ModifiedAt, epic-team validation
**Decision:** `TicketType` {Bug,Task,Story} and `TicketState` {Backlog,Todo,InProgress,InReview,Done} stored as strings via `HasConversion<string>()`. DTOs accept type/state as strings and parse with a case-insensitive `TryParseEnum` (+`Enum.IsDefined`) → 400 on invalid. PUT compares every field (TeamId, EpicId, Title, Description, Type, State) and only advances `ModifiedAt` when something changed. Epic-team constraint validated on create AND update (epic must belong to the ticket's team) → 400. New tickets default to `Backlog` and set `ModifiedAt = CreatedAt`. Ticket→Team and Ticket→Epic FKs are `Restrict`. Completed the deferred ticket delete-guards in Teams (409 if tickets) and Epics (409 if tickets).
**Reasoning:** String enums are readable in the DB and robust to reordering. Explicit parse gives clean 400s (per acceptance) rather than opaque model-binding errors. Field-compare satisfies the "no-op save must not bump ModifiedAt" requirement. Validating epic-team on both paths prevents cross-team epics via create or later edit.
**Module:** M4.1

---

## 2026-07-07 — Ticket UI: team-scoped list entry point + unified create/edit form
**Decision:** Added a team-scoped tickets list at `/teams/:teamId/tickets` (reached via a "Tickets" button on team rows) as the entry point, since the board (M6.2) isn't built yet. A single `TicketFormComponent` handles both create (`/tickets/new`) and edit (`/tickets/:ticketId`). The form has team + epic + type + state selectors; changing the **team** clears the epic selection and reloads that team's epics (mirrors the backend epic-team constraint). The state selector offers only the 5 workflow states.
**Reasoning:** M4.2 needs a reachable/testable ticket surface before the board exists (user approved adding the list). One form for create+edit avoids duplication. Clearing epic on team change prevents submitting a cross-team epic (which the backend would reject with 400 anyway). No transition state-machine is enforced (backend allows any state→any state; the board will drag freely), so all 5 states are always offered.
**Module:** M4.2

---

## 2026-07-07 — Comments: immutable, author from cookie, ticket detail carries comments
**Decision:** `Comment` (TicketId FK Cascade, AuthorId FK Restrict, Body, CreatedAt). Endpoints: `POST` and `GET /api/tickets/{ticketId}/comments` only — no PUT/DELETE (immutable). Author is taken from the session cookie (`ClaimTypes.NameIdentifier`), not the request body. The POST deliberately touches only the `Comments` set, never the `Ticket`, so the ticket's `ModifiedAt` is unaffected. `GET /api/tickets/{id}` now returns a `TicketDetailResponse` that includes `comments[]` (with author email); the list endpoint still returns the lean `TicketResponse`.
**Reasoning:** Matches the spec (immutable comments, comment doesn't bump ticket ModifiedAt, comments shown on ticket detail). Author-from-cookie prevents spoofing. Separate detail vs list DTOs keep list payloads lean while giving the detail view everything it needs.
**Module:** M5.1

---

## 2026-07-07 — Comments UI lives on the ticket edit view
**Decision:** The comments section (`CommentsService` + list + add-comment form) is rendered inside `TicketFormComponent`, shown only in **edit mode** (a ticket must exist). List shows author email + timestamp + body; the add form POSTs and reloads. No edit/delete controls (comments are immutable). Also gave the login card a themed accent (blue→purple top strip + gradient title + glow) to match the dark theme.
**Reasoning:** The ticket detail *is* the edit form, so comments belong there; hiding them on create avoids posting to a non-existent ticket. Reloading after post keeps it simple and correct.
**Module:** M5.2

---

## 2026-07-07 — Board: PATCH state endpoint with no-op ModifiedAt
**Decision:** `PATCH /api/tickets/{id}/state` (body `{ state }`) for drag-and-drop. Validates the enum (400), 404 if missing, and — consistent with the PUT field-compare rule — only advances `ModifiedAt` when the state actually changes. `GET /api/tickets?teamId=` already returns all card fields, so no GET change needed.
**Reasoning:** A dedicated lightweight endpoint keeps drag-drop fast and avoids sending the whole ticket. Keeping the no-op ModifiedAt behavior consistent with PUT prevents spurious timestamp bumps from redundant drops onto the same column.
**Module:** M6.1

---

## 2026-07-07 — Kanban board: signal state + CDK group, optimistic PATCH w/ snap-back
**Decision:** `BoardComponent` at `/teams/:teamId/board` holds all tickets in one signal; columns are derived via `ticketsFor(state)` over a computed filtered list. Columns are connected with `cdkDropListGroup` (auto-connect). On drop, the moved ticket + target state come from the drop event; the state is updated **optimistically** in the signal, then `PATCH /api/tickets/{id}/state` is called — on error the state is reverted (snap-back) and a snackbar shown. Same-column drops are ignored. Filters (type/epic/title) are pure client-side over the signal. Card title links to the ticket detail. Added a "Board" button on team rows.
**Reasoning:** Deriving columns from one signal keeps DnD + filters consistent without juggling per-column arrays or `transferArrayItem` (which wouldn't map back through filters). Optimistic update gives instant feedback; revert-on-error keeps UI truthful. No reorder persistence needed (order isn't a domain concept).
**Module:** M6.2

---

## 2026-07-07 — Register + verify-email UI (completes the auth flow)
**Decision:** Added `/register` (email + password + confirm, with a "check your email" success state and a resend button) and `/verify-email?token=` (reads the token, calls `GET /api/auth/verify-email`, shows verifying/success/error). Both are public routes; login links to register and vice-versa. `AuthService` gained `register`, `verifyEmail`, `resendVerification`. The verification email's link (`APP_BASE_URL/verify-email?token=`) now lands on a real page.
**Reasoning:** Registration was API-only, and the emailed verification link pointed at a non-existent frontend route (dead-ended at the login redirect). These screens make the whole signup→verify→login flow work in the browser. Done now (outside the original M-sequence) at the user's request; overlaps M1.2/M2.2 auth-UI scope that had been deferred.
**Module:** (enhancement; auth UI — relates to M1.2/M2.2)

---

## 2026-07-07 — M7.1 polish: 404 page (other states already in place)
**Decision:** Added a `NotFoundComponent` and changed the wildcard route from `redirectTo: 'teams'` to render it, so unknown URLs show a real 404 (with a link back to teams). The other M7.1 items were already satisfied by earlier modules: every list screen has loading spinner / empty state / error+retry, API errors surface as snackbars (not alerts), and in-flight submit buttons are disabled (login, register, ticket-form; create/edit dialogs close on submit so can't double-fire).
**Reasoning:** No point re-adding states that were built in from M2.2 onward; the only genuine gap was the 404 page.
**Module:** M7.1

---

## 2026-07-08 — Wireframe UI redesign (post-plan enhancement)
**Decision:** Restructured the frontend to match the wireframes in
`Hackathon_Ticketing_System_Requirements_v4.docx`, keeping the dark blue-purple theme.
Key changes: (1) a global top-nav shell (`layout/`) with TICKET TRACKER brand +
Board/Teams/Epics tabs + user menu, replacing per-page toolbars and the old team-first
navigation; (2) a shared `TeamContextService` (selectedTeamId signal + localStorage) so
Board and Epics pick a team via a dropdown; (3) Teams and Epics rebuilt as tables with
counts and delete-disabled-when-nonempty; Epics gains an inline side create/edit panel;
(4) ticket detail rebuilt as a two-panel form+comments view; (5) board relabeled columns
via display-only `STATE_LABELS` (New / Ready for Implementation / In Progress / Ready for
Acceptance / Done) over unchanged enum values. Backend gained `Epic.Description`
(migration `AddEpicDescription`) and ticket/epic **counts** on `TeamResponse`/`EpicResponse`.
Removed the now-orphaned `tickets-list` and `epic-dialog` components.
**Reasoning:** User asked for the wireframe look; confirmed the nav model and display-only
state relabeling. Counts + epic description were required by the wireframe tables/panels.
Types stay Bug/Task/Story (earlier explicit choice), not the wireframe's BUG/FEATURE.
**Module:** Post-plan UI enhancement

---

## 2026-07-08 — UI modernization: design-token system + premium dark theme pass
**Decision:** Introduced a lightweight design system in `styles.scss` as CSS custom
properties (`--app-*`): brand gradient (blue→violet), text tiers, surface/border colors,
semantic colors, per-ticket-type colors (Bug/Task/Story), per-workflow-state colors
(used as board column accents), radii, shadows, and motion easing. Shared primitives
live globally: `.data-table`, `.badge`/`.count-pill`, `.empty-state`, `.skeleton`
shimmer, `.auth-page`/`.auth-card`, `.visually-hidden`. Key calls: (1) system font
stack (Inter→Segoe UI→system-ui) instead of a webfont — no external request, no new
dependency; (2) skeleton loaders replace spinners on board/tables/ticket form;
(3) `mat-flat-button` standardized for primary actions, `mat-stroked-button` for
secondary; (4) Epics row delete changed from the wireframe's ✕ icon button to a
labeled "Delete" stroked button to match the Teams table (consistency over wireframe
fidelity); (5) board cards gained a relative "time ago" stamp (new shared `TimeAgoPipe`)
and an epic pill per the wireframe; (6) route `title`s + real `<title>` for browser tabs;
(7) accessibility: `:focus-visible` rings, `prefers-reduced-motion` support, aria-labels
on nav/columns, visually-hidden table action headers.
**Reasoning:** The wireframe redesign left per-screen ad-hoc styles (duplicated table
CSS, negative-margin form-field hacks, inconsistent buttons). Tokens + shared classes
make every screen pull from one palette/spacing source; `subscriptSizing="dynamic"`
replaces the margin hacks. No backend, API, or business-logic changes; `ng build`
clean and all 3 frontend tests pass.
**Module:** Post-plan UI enhancement (UI modernization)

---

<!--
Future entries go here. Format:

## YYYY-MM-DD — [Short title]
**Decision:** [What was chosen]
**Reasoning:** [Why, in 1–3 sentences]
**Module:** M[X.Y]
-->
