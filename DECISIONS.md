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

<!--
Future entries go here. Format:

## YYYY-MM-DD — [Short title]
**Decision:** [What was chosen]
**Reasoning:** [Why, in 1–3 sentences]
**Module:** M[X.Y]
-->
