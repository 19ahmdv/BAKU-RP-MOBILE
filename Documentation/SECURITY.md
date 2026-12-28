# Security

- Passwords use bcrypt with a high cost factor.
- JWT secrets must be replaced in production.
- Protected REST routes verify JWTs.
- Admin routes verify server-side admin level claims.
- All write operations must be performed server-side.
- WebSocket messages are size-limited and shape-validated.
- Movement updates are distance-checked and invalid updates are corrected.
- Production must use TLS/WSS and rate limiting.
- PostgreSQL credentials must not be committed.
