# Session 1 — Backend Scaffold

## 1. What did AI generate for you, and what did you write or modify yourself?

**AI generated:**

- The entire .NET solution scaffold (solution file, 4 projects, project references)
- Domain entities (`Artist`, `Track`, `DSP`, `TrackDistribution`) and enums (`TrackStatus`, `DistributionStatus`)
- Application interfaces (`IArtistRepository`, `ITrackRepository`, `ITrackDistributionService`, `IJwtTokenService`)
- Infrastructure: `AppDbContext`, repository implementations, `JwtTokenService`, `TrackDistributionService`
- Api: `Program.cs` with DI wiring (controllers, EF Core, JWT, CORS), `appsettings.json`
- User-secrets initialization for the JWT signing key

**I wrote/modified:**

- The SPEC.md, AGENTS.md, opencode.json, and .gitignore (pre-existing before this session)
- I reviewed the AI-generated code and identified 6 issues (the code review findings)
- I made the architectural decisions: React over Angular, SQLite over SQL Server, project structure

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

**Issues introduced by the AI:**

1. **JWT signing key placeholder committed in source** — `appsettings.json` had a placeholder key `"REPLACE_WITH_A_REAL_SECRET_KEY_AT_LEAST_32_CHARS"`. If committed, this could be mistaken for a real key or accidentally used in production. **Fix**: Move the key to user-secrets only, remove from appsettings.json.
2. **JwtTokenService null-forgiving operator** — `_config["Jwt:Key"]!` silently assumes the key exists. If misconfigured, it would throw a cryptic `NullReferenceException` at runtime. **Fix**: Add explicit validation — check the key is present and at least 32 characters, throw a clear `InvalidOperationException` otherwise.
3. **TrackDistributionService no input validation** — Accepts empty or duplicate DSP lists, leading to no-op or duplicate entries. **Fix**: Add validation to reject empty lists and duplicate DSP IDs.
4. **No DTO layer** — Repositories return domain entities directly, coupling the API to the persistence model. **Fix**: Add DTOs in the Application layer and map in controllers.
5. **JWT placeholder in appsettings.json** — A placeholder key committed in source could be mistaken for a real key. **Fix**: Remove from appsettings.json, keep only in user-secrets.

## 3. One thing the AI got wrong that I had to fix

The AI scaffolded `TrackManagement.Api` with a project reference only to `TrackManagement.Application`, but `Program.cs` directly references `TrackManagement.Infrastructure` (for `AppDbContext`, `ArtistRepository`, etc.). This caused 4 build errors on first compile. The fix was adding a project reference from Api to Infrastructure.

**Why it was wrong**: In Clean Architecture, the API layer typically only references Application to stay decoupled from implementation details. But in practice, the API project needs a direct reference to Infrastructure for DI registration — registering `AppDbContext`, concrete repositories, and JWT services in `Program.cs`. The AI followed the "pure" Clean Architecture rule too literally without accounting for the DI wiring requirement, which is a common real-world gotcha.

---

# Session 2 — July 15, 2026

## Project Brief

**Takwene Track Management** — a music distribution take-home assessment. A full-stack app: .NET 10 Clean Architecture Web API (backend) + React 19.2 via Vite (frontend). Manages artists, tracks, and distribution to DSPs (Spotify, Apple Music, YouTube). SQLite via EF Core, JWT auth, 7 API endpoints.

## What We Reviewed

Upon starting, the project was a fresh Clean Architecture scaffold:

| Layer                    | State                                                                                                              |
| ------------------------ | ------------------------------------------------------------------------------------------------------------------ |
| **Domain**         | Entities and enums defined, all in project root — no subfolders                                                   |
| **Application**    | Bare interfaces (`ITrackRepository`, `IArtistRepository`, `ITrackDistributionService`, `IJwtTokenService`) |
| **Infrastructure** | Working implementations (DbContext, repositories, JWT service, distribution service)                               |
| **API**            | Program.cs wired up with DI, JWT, CORS — no controllers, no endpoints                                             |

### Gaps Identified

- No controllers (zero API endpoints)
- No DTOs (request/response models)
- No application exceptions (404/409/400)
- No error handling middleware
- No FluentValidation
- No DI extension methods in Application/Infrastructure layers
- No EF migrations or seed data
- Sensitive config (JWT key) in committed appsettings.json

## Changes Made

### Commit 1 — `feat: initialize solution structure with Clean Architecture scaffold`

- First-ever commit of the project (was previously untracked)
- 31 files, 1243 insertions — all 4 layers, .gitignore, AGENTS.md, SPEC.md, opencode.json

### Commit 2 — `chore: organize domain entities and enums into subfolders`

- Moved entity classes into Domain/Entities/ and enums into Domain/Enums/
- Namespaces unchanged, no import changes needed

### Commit 3 — `chore: add explicit values to enum members`

- Added = 0, = 1, = 2 to TrackStatus and DistributionStatus enum members
- Purely code-level, DB stores enums as strings

## Other Decisions Made

- **appsettings.json** — stripped of ConnectionStrings and Jwt sections; now secret-free and safe to commit
- **appsettings.Development.json** — holds dev JWT key + SQLite connection string; added to .gitignore
- **JwtTokenService** rewritten: accepts IOptions\<JwtOptions\>, validates key ≥ 32 bytes at construction, throws clear InvalidOperationException on misconfiguration instead of NullReferenceException via `!`
- **IJwtTokenService** updated: GenerateToken() now accepts username + optional additionalClaims instead of hardcoded "api-user"
- **Program.cs** fixed: JWT config validated at startup before any DI wiring; no more `!` null-forgiving operator; uses JwtBearerDefaults.AuthenticationScheme
- **New: Application/JwtOptions.cs** — configuration POCO bound from "Jwt" section

## End-of-Session State

Working directory clean, 3 commits on master:

```
963c741 chore: add explicit values to enum members
aa1cd12 chore: organize domain entities and enums into subfolders
0378985 feat: initialize solution structure with Clean Architecture scaffold
```

| Layer                    | Status                                                           |
| ------------------------ | ---------------------------------------------------------------- |
| **Domain**         | ✅ Complete                                                      |
| **Application**    | ⚠️ Missing DTOs, exceptions, validators, DI extension          |
| **Infrastructure** | ⚠️ Missing DI extension, migrations, seed data, config classes |
| **API**            | ❌ No controllers, no error handling middleware                  |

---

# Session 3 — July 16, 2026

## 1. What did AI generate for you, and what did you write or modify yourself?

**AI generated:**
- 3 application-layer exception classes in `Application/Exceptions/`:
  `NotFoundException` (→404), `ConflictException` (→409), `ValidationException` (→400)
- 10 request/response DTOs in `Application/DTOs/` covering all 7 endpoints + auth
- 5 FluentValidation validators + `ValidatorExtensions.NotEmptyOrWhitespace()` shared helper
- Restructured all files into subfolders with matching namespace updates:
  Application → `Interfaces/`, `Options/`, `Exceptions/`; Infrastructure → `Data/`, `Services/`
- `Program.cs` — `AddValidatorsFromAssemblyContaining` registration
- Package references for FluentValidation in both `Application.csproj` and `Api.csproj`
- AGENTS.md update (moved DTOs from API to Application in architecture description)

**I wrote/modified:**
- Directed the architecture: rejected AI's initial placement of DTOs in `Api/DTOs/` — moved them to `Application/DTOs/` where they belong in Clean Architecture
- Caught the whitespace-only validation gap: `NotEmpty()` lets `" "` pass through
- Caught the ISRC regex/message mismatch: error message said `CCXXX-YY-NNNNN` (with hyphens) but regex expected no hyphens

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

**No new security issues introduced in this session.** All changes were additive (new files) or restructures (moves with namespace updates). Pre-existing issues from Session 1 remain:
- `TrackDistributionService` still throws `KeyNotFoundException` (system exception) instead of the new `NotFoundException` (application-layer exception) — deferred to a future commit
- Hardcoded JWT dev key in `appsettings.Development.json` — gitignored, but `dotnet user-secrets` not yet configured
- NuGet vulnerability warnings for `SQLitePCLRaw.lib.e_sqlite3` and `Microsoft.OpenApi` — pre-existing from template packages

## 3. One thing the AI got wrong that you had to fix

**DTO placement.** The AI initially created DTOs in `Api/DTOs/` following the AGENTS.md convention ("API (controllers, DTOs, JWT middleware)"). I moved them to `Application/DTOs/` because in Clean Architecture, the Application layer owns the contracts — the API is just an HTTP adapter and shouldn't define application-level contracts.

**Why it was wrong:** Keeping DTOs in the API layer couples their shape to HTTP concerns. If another consumer (e.g., a gRPC endpoint, background job) needed the same data contracts, they'd have to reference the API project or redefine them. The Application layer is the shared contract boundary — all consumers reference it, and it has no HTTP dependencies.

**Whitespace validation gap:** The initial validators used `NotEmpty()` which treats `" "` as valid. This affected all string fields (Name, Email, Country, Title, Isrc, Genre, Status, Username). Fixed with a shared `NotEmptyOrWhitespace()` extension that checks `!string.IsNullOrWhiteSpace(value?.Trim())`.

**ISRC regex/message mismatch:** The error message said `CCXXX-YY-NNNNN` (with hyphens) but the regex `^[A-Z]{2}[A-Z0-9]{3}\d{2}\d{5}$` expected no hyphens. Fixed the error message to match the actual format: `CCXXXYYNNNNN`.

---

# Session 4 — July 16, 2026

## 1. What did AI generate for you, and what did you write or modify yourself?

**AI generated:**
- 4 entity configuration classes (`ArtistConfiguration`, `TrackConfiguration`, `DspConfiguration`, `TrackDistributionConfiguration`) extracted from inline `OnModelCreating` into `IEntityTypeConfiguration<T>` files
- `Application/DependencyInjection.cs` — `AddApplication()` registering FluentValidation validators
- `Infrastructure/DependencyInjection.cs` — `AddInfrastructure(config)` registering DbContext, repositories, services
- `Infrastructure/Data/DbSeeder.cs` — seed data (3 DSPs, 4 artists, 10 tracks, 8 distributions)
- EF migration (`dotnet ef migrations add InitialCreate`) — Artists, Dsps, Tracks, TrackDistributions tables
- `Program.cs` updates — DI extension calls, migration+seed block, middleware registration
- `.gitignore` — added `*.db-shm` and `*.db-wal`
- Package additions: `FluentValidation.DependencyInjectionExtensions`, `Microsoft.EntityFrameworkCore.Design`

**You wrote/modified:**
- Reordered the work plan: chose to do infrastructure foundation first (entity configs, DI, migration, seed) before services/controllers — data layer first
- Caught the auto-migration risk: `MigrateAsync()` was unconditional, would mutate database in any environment
- Chose the clean commit strategy: infra-only commit, leaving pre-existing controller/service/middleware files unstaged for a separate commit

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

**Auto-migration and seed ran on every startup unconditionally.** `Program.cs` had `db.Database.MigrateAsync()` and `DbSeeder.SeedAsync()` outside any environment check. In production, this would apply schema changes automatically — risky for shared environments, could cause downtime or data loss. **Fix:** Wrapped the entire block in `if (app.Environment.IsDevelopment())`.

**SQLite WAL files not gitignored.** `*.db` was in `.gitignore` but the Write-Ahead Log (`*.db-wal`) and shared memory (`*.db-shm`) files were not. These are transient database artifacts that shouldn't be tracked. **Fix:** Added `*.db-shm` and `*.db-wal` patterns to `.gitignore`.

No new security issues introduced beyond the pre-existing ones (NuGet vulnerability warnings for `SQLitePCLRaw.lib.e_sqlite3` and `Microsoft.OpenApi`, hardcoded dev JWT key in gitignored `appsettings.Development.json`).

## 3. One thing the AI got wrong that you had to fix

**Auto-migration running unconditionally.** The initial `Program.cs` had the migration+seed block without any environment guard. You flagged this as a concern during review — in production or shared environments, `MigrateAsync()` would mutate the database automatically, which is risky. The fix was wrapping it in `if (app.Environment.IsDevelopment())` so it only runs during development.

**Why it was wrong:** For a take-home demo it's convenient, but it sets a bad pattern. Auto-applying migrations on startup is fine for dev but dangerous in production where schema changes need review, rollback plans, and controlled deployment. The fix keeps the convenience for development while being safe by default.

---

# Session 5 — July 16, 2026

## 1. What did AI generate for you, and what did you write or modify yourself?

**AI generated:**
- CancellationToken threading across 15 files (6 interfaces, 3 repositories, 3 services, 3 controllers) — all async methods accept `CancellationToken cancellationToken = default` and pass it through to EF Core calls
- Enum parsing defense-in-depth in `TrackService.UpdateStatusAsync` — replaced `Enum.Parse` with `Enum.TryParse` + guard throwing `FluentValidation.ValidationException`
- Error response consistency fix in `TracksController.GetAll` — replaced handcrafted `BadRequest(new { message })` with `throw new ValidationException(...)` so middleware returns `application/problem+json`
- `[ProducesResponseType]` annotations on all controller actions for OpenAPI schema
- `// NOTE: Demo-only` comment in `AuthService.LoginAsync`
- Commit of 17 files (10 new controllers/middleware/services + 7 modified existing files)

**I wrote/modified:**
- Identified all 5 code review concerns during review (auth stub, error shape inconsistency, fragile enum parsing, missing CancellationToken, missing response type annotations)
- Directed the implementation plan and ordering
- Approved the commit message after correcting it (original draft described it as "refactoring" instead of "adding new files")
- Wrote this DECISIONS.md entry
- Did not write any code directly

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

**No new security issues introduced in this session.** All changes were additive enhancements (CancellationToken, error consistency, type annotations) or defense-in-depth (enum TryParse guard). Pre-existing issues remain:
- `AuthService` being a demo stub (no credential verification) — flagged in review and documented with `// NOTE: Demo-only` comment. Accepted as intentional.
- NuGet vulnerability warnings for `SQLitePCLRaw.lib.e_sqlite3` and `Microsoft.OpenApi` — pre-existing from template packages, not addressed this session
- Hardcoded dev JWT key in gitignored `appsettings.Development.json` — not addressed this session

## 3. One thing the AI got wrong that you had to fix

**Wrong `ValidationException` constructor overload in `TracksController.cs`.** The AI wrote `throw new ValidationException("status", "Status must be Draft, Submitted, or Distributed.")` using a two-string constructor that doesn't exist in FluentValidation 12.x. This caused a build error. The fix was `throw new ValidationException(new[] { new ValidationFailure("status", "...") })` — the correct constructor takes `IEnumerable<ValidationFailure>`.

Additionally, the AI omitted `using FluentValidation.Results;` in both `TracksController.cs` and `TrackService.cs` (needed for the `ValidationFailure` type), causing a second build failure.

**Why it was wrong:** The AI hallucinated a constructor overload for `FluentValidation.ValidationException` that doesn't exist in the FluentValidation 12.x API. It also assumed `ValidationFailure` would be resolved through the existing `using FluentValidation;` directive, but `ValidationFailure` lives in the `FluentValidation.Results` sub-namespace. These are typical LLM mistakes — inventing APIs and misremembering namespace hierarchies for commonly used libraries.

---

# Session 6 — July 16, 2026

## 1. What did AI generate for you, and what did you write or modify yourself?

**AI generated:**
- Entire `client/` scaffold — Vite + React 19.2 + TypeScript project setup (`package.json`, `tsconfig.json`, `vite.config.ts`, `index.html`)
- `src/api/tracks.ts` — typed fetch wrappers for `GET /api/tracks` and `GET /api/tracks/{id}`
- `src/pages/TrackList.tsx` — table view with status dropdown filter (All / Draft / Submitted / Distributed), clickable row navigation to detail
- `src/pages/TrackDetail.tsx` — full track info card + distribution table (DSP name, status, submitted date), back link to list
- `src/App.tsx` — routing setup with react-router-dom (two routes: `/` and `/tracks/:id`)
- `src/main.tsx` — BrowserRouter wrapper
- `src/App.css` and `src/index.css` — clean, minimal styling
- `vite.config.ts` — proxy config forwarding `/api` to `http://localhost:5005`
- `README.md` — setup instructions, JWT retrieval examples, architecture note, seed data summary

**I wrote/modified:**
- Decided to drop the OpenAPI UI entirely after questioning its necessity (asked "is adding an api ui necessary for this small project?")
- Decided not to add a "Create Track" form to the frontend after reviewing the original task spec — the spec only required two read-only views
- Reviewed all generated files and identified three issues before commit: the page title was "client" instead of something meaningful, there was no error messaging when the API is down (silent catch → empty table), and missing error styles
- Approved the commit after review

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

**No new security issues introduced in this session.** The frontend is a static SPA that only calls `[AllowAnonymous]` GET endpoints — no tokens stored, no write endpoints exposed. Pre-existing issues remain:
- Auth is a demo stub (any username gets a JWT) — intentional and documented
- Dev JWT key in gitignored `appsettings.Development.json` — not addressed in this session
- CORS scoped to `http://localhost:5173` — correct and not wide open

## 3. One thing the AI got wrong that you had to fix

**Proposing an unnecessary OpenAPI UI.** The initial plan included adding Scalar.AspNetCore (an OpenAPI UI library) with a document transformer to add the "Authorize" button for JWT. I pushed back twice — first asking "why scalar not swagger ui?" and then "is adding an api ui necessary for this small project?" The answer was no: the spec didn't require any UI, and the raw `/openapi/v1.json` endpoint was already served. Anyone who wants a UI can paste that into editor.swagger.io or use Postman.

**Why it was wrong:** The AI assumed more tooling was better and suggested a dependency that added complexity with no spec requirement behind it. The project already had 7 NuGet vulnerabilities flagged for `Microsoft.OpenApi` — adding another OpenAPI package would add more surface area for zero value. The fix was dropping the entire task and focusing on what was actually spec'd: the React frontend and README.
