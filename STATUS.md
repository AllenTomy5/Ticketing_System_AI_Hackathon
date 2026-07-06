# STATUS.md — Live Project State

> **Read this file FIRST in every session.** Trust it as the index; only open specific files relevant to the current module.
>
> **Update this file LAST before ending every session** — finished or mid-module. An out-of-date status file is worse than none.

---

## Snapshot

- **Last updated:** 2026-07-06 (reconciliation pass against actual disk state)
- **Current module:** M0.2 — EF Core setup and migrations infrastructure
- **Overall progress:** 1 / 17 modules complete
- **Last commit:** *(none — repo is not yet under git; see Known Issues)*

---

## Current Module In Progress

```
Module: M0.2 — EF Core setup and migrations infrastructure
Started: <not yet started>
Checklist:
  [ ] Add NuGet packages: Microsoft.EntityFrameworkCore, Npgsql.EntityFrameworkCore.PostgreSQL, EF Core Design
  [ ] ApplicationDbContext.cs created under Data/
  [ ] DbContext registered in Program.cs with BACKEND_DB_CONNECTION connection string
  [ ] Initial migration created (dotnet ef migrations add InitialCreate)
  [ ] context.Database.MigrateAsync() called on startup in Program.cs
  [ ] Fresh DB is schema-only (zero rows) — no seed data
  [ ] /health still returns 200 after DB wiring
Blockers / open questions: none
Next concrete step: Add EF Core + Npgsql packages to TicketingSystem.Api.csproj, then create Data/ApplicationDbContext.cs
```

---

## Completed Modules

| Module | Summary | Key files | Date |
|---|---|---|---|
| M0.1 | Repo scaffold + Docker Compose (4 services) + `/health` endpoint + CORS. Angular scaffolded with Material/CDK. | `docker-compose.yml`, `backend/Dockerfile`, `backend/TicketingSystem.Api/Program.cs`, `frontend/` scaffold | 2026-06-29 |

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
│       ├── TicketingSystem.Api.csproj   # net8.0 — NO EF/Npgsql packages yet
│       ├── Program.cs            # CORS "AllowAngular" + MapGet /health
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

*Not yet created (all M0.2+): `backend/.../Data/`, `Models/`, `Controllers/`, `DTOs/`, `Services/`, `Middleware/`, migrations; frontend feature folders (`core/`, `shared/`, `auth/`, `teams/`, `epics/`, `tickets/`, `board/`).*

---

## Key Entities / Models Implemented

- *(none yet — first entities come in M0.2/M1.1)*

---

## Implemented API Endpoints

- `GET /health` → 200 `"healthy"`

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
