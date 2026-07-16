# Decisions & AI Usage

## 1. What did AI generate, and what did I write or modify myself?

AI generated the large majority of the code volume: the initial four-project Clean
Architecture scaffold, domain entities and enums, repository implementations and the
`DbContext`, the JWT token service, exception types, DTOs and FluentValidation
validators, EF Core entity configurations and the initial migration, seed data,
controllers and error-handling middleware, `CancellationToken` threading across the
async call chain, and the entire React/Vite frontend (both pages, routing, API client,
styling) plus the README.

What I did was drive every architectural and scope decision, and catch the mistakes AI
introduced along the way:

- Chose React over Angular, SQLite over SQL Server, and where things belong in Clean
  Architecture — e.g. rejected AI's initial placement of DTOs in the API project and
  moved them to Application, since that's the shared contract boundary all consumers
  should reference, not an HTTP-layer concern.
- Reviewed every AI-generated change before committing, and caught concrete bugs:
  a whitespace-only validation gap (`NotEmpty()` lets `" "` through), an ISRC error
  message that didn't match its own regex, an unconditional production database
  migration, a hallucinated FluentValidation constructor (see Q3), and a missing
  project reference that broke the build on first compile.
- Made deliberate scope cuts against what the AI proposed — declined a "Create Track"
  frontend form and an OpenAPI UI (Scalar), in both cases after checking against the
  actual task spec and confirming neither was asked for.
- Set the commit strategy — kept infrastructure and feature work in separate,
  reviewable commits, and corrected a commit message that mischaracterized new files
  as a "refactor."
- Did not write most of the implementation code by hand. My time went into review,
  direction, and catching what the AI got wrong — not typing boilerplate.

## 2. What security issues did I find (or introduce) in the AI-generated code? How did I handle them?

Most notable, roughly in order of severity:

- **Unconditional database migration and seed on startup.** `Program.cs` ran
  `MigrateAsync()` and the seeder with no environment check — in a real deployment
  this would apply schema changes automatically on every startup, which is dangerous
  for a shared or production environment. **Fix:** wrapped the block in
  `if (app.Environment.IsDevelopment())`.
- **JWT signing key placeholder committed to source.** The initial scaffold put a
  placeholder key directly in `appsettings.json`. Even as a placeholder, a committed
  key is one copy-paste away from being mistaken for real. **Fix:** moved it to
  `dotnet user-secrets` for local dev and stripped `appsettings.json` of both the
  connection string and JWT sections entirely.
- **Silent null-forgiving operator on the JWT key.** `JwtTokenService` read config
  with `_config["Jwt:Key"]!`, which would throw a cryptic `NullReferenceException` if
  misconfigured. **Fix:** explicit validation (key present, ≥32 bytes) that throws a
  clear `InvalidOperationException` at startup instead.
- **No validation on the distribute endpoint.** `TrackDistributionService` originally
  accepted empty or duplicate DSP-id lists, which could create no-op or duplicate
  distribution records. **Fix:** added validation rejecting both.
- **SQLite WAL/SHM files untracked by `.gitignore`.** `*.db` was ignored but the
  write-ahead-log and shared-memory files weren't. **Fix:** added `*.db-shm` and
  `*.db-wal` patterns.

What I knowingly left as-is, and why: the auth endpoint is an intentional demo stub
(any username issues a valid token, no real credential check) — the task requires
JWT-*protection*, not a full identity system, so I documented this in code with a
`// NOTE: Demo-only` comment rather than building real user auth that wasn't asked
for. I also didn't chase the pre-existing NuGet advisory warnings on
`SQLitePCLRaw.lib.e_sqlite3` and `Microsoft.OpenApi` — they come from template-level
transitive packages, not from anything written in this project, and weren't a good
use of the time available.

## 3. One thing the AI got wrong that I had to fix

The question asks for one, but I'm including three, since each surfaces a different
category of AI mistake worth flagging rather than just repeating the same lesson.

**1. Whitespace-only values passed validation.** The initial validators used
`NotEmpty()`, which treats `" "` as valid — a single space would pass validation on
every string field in the project (Name, Email, Country, Title, Isrc, Genre, Status,
Username) and get persisted.

*Why it was wrong:* `NotEmpty()` only checks for null/empty, not whitespace-only
content — a distinction that's easy to gloss over since both look "empty enough" in
casual testing. Unlike a compiler error, this doesn't announce itself; the code
builds and runs fine, and only breaks if someone actually submits whitespace. Fixed
with a shared `NotEmptyOrWhitespace()` extension checking
`!string.IsNullOrWhiteSpace(value?.Trim())`, applied everywhere `NotEmpty()` had been
used on a string.

**2. A hallucinated FluentValidation constructor.** In the tracks controller, the
AI wrote `throw new ValidationException("status", "Status must be Draft, Submitted,
or Distributed.")` — a two-string constructor that doesn't exist on FluentValidation's
`ValidationException`. It also assumed `ValidationFailure` would resolve through the
existing `using FluentValidation;` directive, when it actually lives in
`FluentValidation.Results`. Both caused build failures.

*Why it was wrong:* it invented an API surface for a real, widely-used library
instead of checking the actual signature in the installed version (FluentValidation
12.x) — a classic case of pattern-matching to a plausible-looking overload rather
than the real one. The actual constructor takes an `IEnumerable<ValidationFailure>`;
fixed with `throw new ValidationException(new[] { new ValidationFailure("status",
"...") })` plus the missing `using` directive.

**3. A missing project reference from Api to Infrastructure.** The initial scaffold
gave the Api project a reference only to Application, following Clean Architecture's
dependency rule literally — but `Program.cs` needs a direct reference to
Infrastructure to register `AppDbContext` and the concrete repositories in DI. This
caused four build errors on the first compile.

*Why it was wrong:* the AI applied "API only depends on Application" without
accounting for the practical exception every real Clean Architecture project makes
at the composition root — DI wiring has to reference concrete implementations
somewhere, and `Program.cs` is that place. Fixed by adding the missing reference.
