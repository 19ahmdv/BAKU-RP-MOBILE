# Real-time protocol

Connect to `ws://host:8080/ws` or `wss://host/ws`.

## Authenticate

```json
{"type":"auth","token":"<JWT>"}
```

## Player movement

```json
{"type":"move","x":12.5,"y":0,"z":4,"yaw":90}
```

The server rejects implausible movement and sends:

```json
{"type":"correct_position","position":{"x":0,"y":0,"z":0}}
```

## Global chat

```json
{"type":"chat","text":"Salam"}
```

## Proximity chat

```json
{"type":"proximity_chat","text":"Buradayam"}
```

The server forwards proximity chat only to players within 50 world units.

## Vehicle synchronization

```json
{"type":"vehicle_sync","id":"<uuid>","position":{"x":1,"y":0,"z":2},"rotation":{"x":0,"y":90,"z":0}}
```
