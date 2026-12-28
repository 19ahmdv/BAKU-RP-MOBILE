# Setup and run

## Prerequisites

- Docker and Docker Compose
- Node.js 20+
- Unity 2022.3 LTS or newer
- PostgreSQL is provided by Docker

## 1. Configure environment

```bash
cp .env.example .env
```

Replace `JWT_SECRET` and `ADMIN_BOOTSTRAP_TOKEN` with random values:

```bash
openssl rand -hex 48
```

## 2. Start PostgreSQL and the game server

```bash
docker compose up --build
```

The API and WebSocket server listens on `http://localhost:8080`.
Docker health is available at `GET /health`.

## 3. Run locally without Docker

```bash
npm --prefix Backend ci
npm --prefix Backend run migrate
npm --prefix Backend run dev
```

Set `DATABASE_URL` in `.env` to a reachable PostgreSQL instance.

## 4. Open Unity

Open `Client/Unity` in Unity Hub. The client uses the local server by default.
To use another host, change `AuthApi.BaseUrl` to an HTTPS/WSS endpoint.

For a first test scene, create an empty GameObject and add:

- `WorldBootstrap`
- `RealtimeClient`
- `RemotePlayerManager`

Add a `CharacterController`-based player GameObject and attach
`PlayerController`.

## 5. Android

1. Switch Build Platform to Android.
2. Set minimum API level to Android 7.0 (24) and target latest supported.
3. Set scripting backend to IL2CPP and ARM64.
4. Add Internet, fine location if needed, microphone, and record audio permissions.
5. Configure Keystore, package name (for example `com.bakurp.mobile`), and signing.
6. Build APK for testing or Android App Bundle for Play Store.

## 6. iOS

1. Switch Build Platform to iOS.
2. Set minimum iOS 13.
3. Set bundle identifier.
4. Configure signing team and microphone usage description.
5. Build, open the Xcode project, and archive for App Store Connect.
