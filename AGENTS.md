# AGENTS.md — working agreement for this repo

## Stack (fixed)

- Backend: .NET 10 (LTS) Web API, EF Core, provider: SQLite
- Frontend: React 19.2, built with Vite
- Auth: JWT bearer; signing key comes from user-secrets / env — never hardcoded

## Architecture

- Clean Architecture: Domain (entities, no dependencies) → Application (use
  cases, interfaces, validation) → Infrastructure (EF Core, repositories) →
  API (controllers, DTOs, JWT middleware)
- Controllers only orchestrate — no business logic or direct EF Core calls in
  controllers
- DTOs in/out; never expose EF entities directly on the wire

## Security defaults — self-check before every commit

- No secrets, connection strings, or JWT signing keys in source or
  appsettings.json. Use `dotnet user-secrets` locally; commit only a
  `.env.example` / placeholder with dummy values
- All EF Core access goes through parameterized/LINQ queries, never
  string-concatenated SQL
- Every POST/PATCH validates its input and returns a structured 400, not a
  500 with a stack trace
- CORS is scoped to the frontend's actual origin, not `*`
- JWT has a sane expiration and a real (non-template, non-hardcoded) signing key

## Git workflow

- **Before creating any new commit**: state the exact message you intend
  to create and why, in your reply, and wait for my explicit approval before
  running the commit command.
- **Before every commit**: show me what's about to be committed (`git status`
- / `git diff --staged`) and wait for approval. Also enforced via permissions.
- Commit after each meaningful unit of work — entities → migrations → seed
  data → each endpoint → JWT → each frontend view — not one giant commit at
  the end
- Write real commit messages describing what changed and why
- Never force-push, never rewrite shared history
- Never commit: bin/, obj/, node_modules/, dist/, .env, or any file
  containing a real secret

## Honesty logging (for DECISIONS.md, which I write myself)

- When you generate a nontrivial chunk of code, say so plainly in your reply
  so it can be logged
- If you introduce or notice a security issue, fix it AND call it out
  explicitly in your reply — don't fix it silently
- Don't draft DECISIONS.md content for me. That file is my own honest
  reflection, not AI output
