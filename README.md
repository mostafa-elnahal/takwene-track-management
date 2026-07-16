# Track Management API

Music distribution track management system — .NET 10 Web API + React 19.2 frontend.

## Architecture

Clean Architecture with four layers:

```
Domain        — Entities, enums (no dependencies)
Application   — DTOs, interfaces, services, validation (depends on Domain)
Infrastructure — EF Core, repositories, JWT service (depends on Application)
Api           — Controllers, middleware, startup (depends on Application + Infrastructure)
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 22+](https://nodejs.org/)

## Backend setup

```bash
cd api/src/TrackManagement.Api

# Set a signing key (replace with a real 256-bit key in production)
dotnet user-secrets set "Jwt:Key" "a9799f1f-e5e8-47e9-9f8e-bc6c9d4a3b21-dev-key-32chars"
dotnet user-secrets set "Jwt:Issuer" "TrackManagementApi"
dotnet user-secrets set "Jwt:Audience" "TrackManagementClient"

# Run (migrations run automatically in Development)
dotnet run
```

The API starts at `http://localhost:5005`.

### Obtaining a JWT

JWT is required for write endpoints (`POST /api/tracks`, `PATCH /api/tracks/{id}/status`, `POST /api/tracks/{id}/distribute`, `POST /api/artists`). The auth service is a demo stub — any username is accepted:

```bash
curl -X POST http://localhost:5005/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"demo"}'
```

Returns `{"token":"eyJ..."}`. Include the token in subsequent requests:

```bash
curl -X POST http://localhost:5005/api/tracks \
  -H "Authorization: Bearer eyJ..." \
  -H "Content-Type: application/json" \
  -d '{"title":"New Track","artistId":1,"isrc":"USABC1234567","releaseDate":"2026-08-01","genre":"Pop"}'
```

## Frontend setup

```bash
cd client
npm install
npm run dev
```

Opens at `http://localhost:5173`. The Vite dev server proxies `/api` requests to the .NET backend.

### Views

- **Track List** (`/`) — all tracks with status filter (All / Draft / Submitted / Distributed)
- **Track Detail** (`/tracks/:id`) — full track info + distribution statuses per DSP

## Seed data

On first run in Development mode, the database is seeded with:

- 4 artists
- 10 tracks (spanning Pop, Afrobeats, Electronic, Rock, Hip-Hop)
- 3 DSPs (Spotify, Apple Music, YouTube)
- 8 track distributions (pending / live / rejected)
