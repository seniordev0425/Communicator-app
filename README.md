# Communicator App

Production-oriented sample communicator built for assessment purposes.

- **Frontend:** React + Vite
- **Backend:** ASP.NET Core (.NET 8, minimal API)
- **Storage:** In-memory repositories (no external database)

## Overview

This project implements a lightweight user-to-user communicator with authentication, message delivery, offline-safe sending, and baseline security controls.

Primary goals:
- Keep code simple and maintainable
- Demonstrate clean architecture boundaries
- Satisfy core messaging requirements with practical trade-offs

## Implemented Features

- Registered users only (`/auth/register`, `/auth/login`)
- Authenticated user list (`/users`)
- Direct messaging (`/messages/send`)
- Conversation and inbox retrieval (`/messages/thread/{userId}`, `/messages/inbox`)
- Offline send queue with retry on reconnect
- Presence indicator (`online`/`offline`) in user list
- Receiver-side notifications:
  - unread badges per sender
  - in-app "new message" alert
- Modern messenger-like UI (chat sidebar + conversation pane)

## Solution Structure

### Backend (`backend`)

- `Api/Endpoints`: HTTP endpoint mapping per feature
- `Api/Middleware`: exception handling and security headers
- `Core/Services`: business logic
- `Infrastructure/Data`: in-memory repositories
- `Application/DTOs`: API contracts
- `Application/Validators`: FluentValidation rules
- `Common`: shared utilities (claims accessor, validation helpers)
- `Program.cs`: composition root and middleware pipeline

### Frontend (`frontend/src`)

- `features/auth`: auth API + hook + form
- `features/users`: users API + hook + list UI
- `features/messages`: messages API + hook + queue service + conversation UI
- `shared/api`: centralized API client and unauthorized handling
- `shared/constants`: storage keys
- `config`: environment config parsing
- `App.jsx`: app shell and feature composition

## Security Baseline

- JWT authentication with issuer/audience/signing key validation
- Password hashing via PBKDF2 + per-user salt
- Protected endpoints with `[Authorize]` / endpoint auth groups
- Request validation with FluentValidation
- Message idempotency (`clientMessageId`) to prevent duplicate sends on retries
- Rate limiting policies for auth and realtime polling endpoints
- Security headers middleware:
  - `Content-Security-Policy`
  - `X-Frame-Options`
  - `X-Content-Type-Options`
  - `Referrer-Policy`
  - `Permissions-Policy`
- Global exception middleware returning safe error payloads

## Technical Trade-offs

Intentional simplifications for scope and delivery speed:

- In-memory data only (state resets on backend restart)
- Polling-based updates (2s) instead of WebSocket/SignalR push
- Bearer token in client-managed storage (HttpOnly cookie flow deferred)

These choices keep implementation straightforward while preserving clear upgrade paths.

## Configuration

### Backend (`backend/appsettings*.json`)

- `Jwt:Key` (required, minimum 32 chars)
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpiryHours`
- `Cors:AllowedOrigins`

### Frontend

- `VITE_API_BASE_URL` (optional, defaults to `http://localhost:5062`)

## Local Development

### Prerequisites

- .NET SDK 8+
- Node.js 20+ (or current LTS)

### Start backend

```bash
cd backend
dotnet run
```

### Start frontend

```bash
cd frontend
npm install
npm run dev
```

Open: `http://127.0.0.1:5173`

## Test Commands

### Backend tests

```bash
cd backend/tests/Backend.UnitTests
dotnet test
```

### Frontend tests

```bash
cd frontend
npm test
```

## Future Improvements

- Replace in-memory repositories with persistent storage (EF Core + SQL)
- Move from polling to realtime delivery (SignalR/WebSockets)
- Introduce refresh tokens and HttpOnly cookie session model
- Add richer integration/e2e test coverage

