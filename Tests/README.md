# Tests

Run backend unit tests:

```bash
npm --prefix Backend ci
npm --prefix Backend test
```

Run PostgreSQL integration manually:

```bash
docker compose up -d postgres
npm --prefix Backend run migrate
curl http://localhost:8080/health
```
