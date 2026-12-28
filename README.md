# BAKU RP MOBILE

A cross-platform mobile RolePlay game foundation for Android and iOS.

> This repository contains a working online vertical slice: PostgreSQL-backed
> accounts and persistent player economy, JWT authentication, real-time
> movement/chat/vehicle state, and a Unity 3D mobile client. It is not a
> commercial-scale GTA clone or a prebuilt 3D map.

## Repository layout

- `Client/Unity` - Unity 3D Android/iOS client
- `Server` - Node.js WebSocket authoritative game server
- `Backend` - REST API and shared server services
- `Database` - PostgreSQL schema and migrations
- `Documentation` - setup, architecture, protocol, and build guides
- `Assets` - art and content guidance
- `Tests` - integration and load-test documentation
- `.github/workflows` - automated backend validation

## Quick start

```bash
cp .env.example .env
docker compose up --build
npm --prefix Backend ci
npm --prefix Backend run migrate
npm --prefix Backend test
```

Then open `Client/Unity` in Unity 2022.3 LTS or newer. Use the
`Documentation/SETUP.md` guide to configure the API and WebSocket URLs.

## Working systems

- Account registration and login with Argon2-password hashing and JWT
- PostgreSQL player profiles, cash, bank, inventory, and vehicle persistence
- Server-authoritative movement limits and real-time player broadcasting
- Server-authoritative vehicle enter/exit synchronization
- Global chat and proximity chat
- REST endpoints for profile, bank, inventory, jobs, and admin actions
- Mobile joystick, jump, sprint, interaction, phone, and vehicle controls
- Character customization, profile UI, phone UI, and economy hooks
- Dockerized PostgreSQL and API/game server

## Public API

See `Documentation/API.md` and `Documentation/PROTOCOL.md`.
