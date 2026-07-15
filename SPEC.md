# SPEC.md — Track Management API (music distribution take-home)

This is the single source of truth for scope. It is loaded into context every
session via `opencode.json` → `instructions`. Do not add features beyond what's
listed here without asking first — the brief is graded partly on not over-building.

## Stack

- Backend: **.NET 10** (current LTS) Web API
- Frontend: **React 19.2** (current stable) via Vite
- DB: SQLite via EF Core

## Domain

A music distribution company manages artists and their tracks, and distributes
tracks to DSPs (Spotify, Apple Music, YouTube, ...).

## Data model

- **Artist** — id, name, email, country
- **Track** — id, title, artist_id (FK → Artist), isrc (unique), release_date,
  genre, status (`draft` | `submitted` | `distributed`)
- **DSP** — id, name (Spotify / Apple Music / YouTube)
- **TrackDistribution** — id, track_id (FK → Track), dsp_id (FK → DSP),
  submitted_at, status (`pending` | `live` | `rejected`)

## Backend — .NET 10 Web API

- EF Core with real migrations (no `EnsureCreated`)
- Clean Architecture layering — pick and document the exact split
  (e.g. Domain / Application / Infrastructure / API) in README.md
- Input validation on every write endpoint, with meaningful 4xx error bodies —
  never a raw 500 / stack trace back to the client
- At least one endpoint behind JWT auth. Decide up front how a caller obtains a
  token (seed/login endpoint, script, whatever) — README.md must explain this step
- Seed data: 3+ artists, 8+ tracks spanning multiple genres and all three
  statuses, 3 DSPs

### Endpoints

| Method | Route                      | Notes                                              |
|--------|-----------------------------|-----------------------------------------------------|
| POST   | /api/artists                | Create an artist                                     |
| GET    | /api/artists                | List all artists                                     |
| POST   | /api/tracks                 | Create a track for an artist                         |
| GET    | /api/tracks                 | List tracks; filters `?artistId=&genre=&status=`      |
| GET    | /api/tracks/{id}             | Track details incl. its DSP distribution statuses    |
| POST   | /api/tracks/{id}/distribute   | Submit a track to one or more DSPs                    |
| PATCH  | /api/tracks/{id}/status       | Update a track's status                               |

## Frontend — React 19.2 (Vite)

- **Track List** view — all tracks with artist name, genre, status; filterable
  by status
- **Track Detail** view — full track info + which DSPs it's been distributed
  to + their statuses
- No design system required, functional over pretty

## Explicitly out of scope (don't build unless asked)

- Auth/authorization beyond the single JWT-protected route (no full user/roles system)
- Payments, royalties, analytics dashboards
- Docker/CI pipelines (fine as a bonus, not required)

## Submission requirements (context for commit/README/DECISIONS discipline)

- GitHub repo, clean incremental commit history — never squash into one commit
- README.md — setup, how to run migrations, how to obtain a JWT
- DECISIONS.md — three questions about AI use, security issues found/introduced,
  and one thing the AI got wrong. **I write this myself from my own notes —
  don't draft it for me.**
- Due 5 days from receipt of the brief (weekends included)
