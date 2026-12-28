# Backend API

All protected endpoints require:

```http
Authorization: Bearer <JWT>
```

## Health

`GET /health`

## Register

`POST /api/auth/register`

```json
{"username":"baku_player","password":"strong-password"}
```

Returns a JWT and user identity.

## Login

`POST /api/auth/login`

## Profile

`GET /api/profile`

`PATCH /api/profile`

```json
{"character":{"skin":2,"hair":3,"clothing":4}}
```

## Bank

`POST /api/bank/transfer`

```json
{"amount":1000}
```

## Admin action

`POST /api/admin/action`

```json
{"action":"grant_cash","targetUsername":"baku_player","amount":5000}
```

Server permissions are checked using `admin_level` from signed JWT claims.
