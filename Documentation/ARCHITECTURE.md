# Architecture

The deployment has one authoritative game process per region and one
PostgreSQL primary. Unity clients communicate only through JWT-authenticated
REST endpoints and the WebSocket game protocol.

```text
Unity Android/iOS
       |
       +-- REST (accounts, profile, economy, admin)
       |
       +-- WebSocket (movement, chat, vehicle state)
                |
                v
        Game + API server
                |
                v
           PostgreSQL
```

The server owns state validation, bans, chat limits, movement bounds, economy
transactions, and persisted disconnect state. Clients are presentation and
prediction only.

For horizontal scaling, place a load balancer in front of game processes and
move shared presence, WebSocket session routing, vehicle state, and chat to
Redis. PostgreSQL remains the durable source for accounts and economy.
