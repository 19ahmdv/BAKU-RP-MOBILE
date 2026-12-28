import "dotenv/config";
import express, { Request, Response, NextFunction } from "express";
import { createServer } from "node:http";
import { randomUUID } from "node:crypto";
import bcrypt from "bcryptjs";
import jwt from "jsonwebtoken";
import { WebSocketServer, WebSocket } from "ws";
import { z } from "zod";
import { pool } from "./db.js";
import { isServerMovable, type Vector } from "./world.js";

const app = express();
app.use(express.json({ limit: "64kb" }));

const JWT_SECRET = process.env.JWT_SECRET ?? "development-only-change-me";
const PORT = Number(process.env.PORT ?? 8080);

type Claims = { sub: string; username: string; role: string; adminLevel: number };

function signToken(claims: Claims): string {
  return jwt.sign(claims, JWT_SECRET, { expiresIn: "7d" });
}

function requireAuth(req: Request, res: Response, next: NextFunction) {
  const header = req.headers.authorization;
  if (!header?.startsWith("Bearer ")) return res.status(401).json({ error: "Authentication required" });
  try {
    (req as Request & { claims: Claims }).claims = jwt.verify(header.slice(7), JWT_SECRET) as Claims;
    next();
  } catch {
    res.status(401).json({ error: "Invalid or expired token" });
  }
}

const credentialsSchema = z.object({
  username: z.string().regex(/^[a-zA-Z0-9_]{3,24}$/),
  password: z.string().min(8).max(128)
});

app.get("/health", (_req, res) => res.json({ ok: true, time: new Date().toISOString() }));

app.post("/api/auth/register", async (req, res) => {
  const parsed = credentialsSchema.safeParse(req.body);
  if (!parsed.success) return res.status(400).json({ error: "Invalid credentials" });
  const { username, password } = parsed.data;
  const id = randomUUID();
  const passwordHash = await bcrypt.hash(password, 12);
  const client = await pool.connect();
  try {
    await client.query("BEGIN");
    await client.query(
      "INSERT INTO users(id, username, password_hash) VALUES($1,$2,$3)",
      [id, username, passwordHash]
    );
    await client.query(
      "INSERT INTO player_profiles(user_id, display_name) VALUES($1,$2)",
      [id, username]
    );
    await client.query("COMMIT");
  } catch (error: unknown) {
    await client.query("ROLLBACK");
    const duplicate = (error as { code?: string }).code === "23505";
    return res.status(duplicate ? 409 : 500).json({ error: duplicate ? "Username already exists" : "Registration failed" });
  } finally {
    client.release();
  }
  const claims: Claims = { sub: id, username, role: "player", adminLevel: 0 };
  res.status(201).json({ token: signToken(claims), user: { id, username } });
});

app.post("/api/auth/login", async (req, res) => {
  const parsed = credentialsSchema.safeParse(req.body);
  if (!parsed.success) return res.status(400).json({ error: "Invalid credentials" });
  const { username, password } = parsed.data;
  const result = await pool.query(
    "SELECT id,username,password_hash,role,admin_level,banned_at FROM users WHERE username=$1",
    [username]
  );
  const user = result.rows[0];
  if (user?.banned_at) return res.status(403).json({ error: "Account banned" });
  if (!user || !(await bcrypt.compare(password, user.password_hash))) {
    return res.status(401).json({ error: "Invalid username or password" });
  }
  const claims: Claims = {
    sub: user.id,
    username: user.username,
    role: user.role,
    adminLevel: user.admin_level
  };
  res.json({ token: signToken(claims), user: { id: user.id, username: user.username, role: user.role } });
});

app.get("/api/profile", requireAuth, async (req, res) => {
  const claims = (req as Request & { claims: Claims }).claims;
  const result = await pool.query(
    `SELECT u.username,u.role,u.admin_level,p.display_name,p.cash,p.bank,p.level,p.experience,
            p.position,p.character,p.inventory,p.updated_at
     FROM users u JOIN player_profiles p ON p.user_id=u.id WHERE u.id=$1`,
    [claims.sub]
  );
  if (!result.rows[0]) return res.status(404).json({ error: "Profile not found" });
  res.json(result.rows[0]);
});

app.patch("/api/profile", requireAuth, async (req, res) => {
  const claims = (req as Request & { claims: Claims }).claims;
  const schema = z.object({
    character: z.object({ skin: z.number().int().min(0).max(7), hair: z.number().int().min(0).max(8), clothing: z.number().int().min(0).max(12) }).optional(),
    position: z.object({ x: z.number(), y: z.number(), z: z.number() }).optional()
  });
  const parsed = schema.safeParse(req.body);
  if (!parsed.success) return res.status(400).json({ error: "Invalid profile data" });
  await pool.query(
    `UPDATE player_profiles SET
       character=COALESCE($2,character),
       position=COALESCE($3,position),
       updated_at=NOW()
     WHERE user_id=$1`,
    [claims.sub, parsed.data.character ?? null, parsed.data.position ?? null]
  );
  res.json({ ok: true });
});

app.post("/api/bank/transfer", requireAuth, async (req, res) => {
  const claims = (req as Request & { claims: Claims }).claims;
  const schema = z.object({ amount: z.number().int().positive().max(1000000) });
  const parsed = schema.safeParse(req.body);
  if (!parsed.success) return res.status(400).json({ error: "Invalid amount" });
  const client = await pool.connect();
  try {
    await client.query("BEGIN");
    const result = await client.query("SELECT cash,bank FROM player_profiles WHERE user_id=$1 FOR UPDATE", [claims.sub]);
    if (!result.rows[0] || result.rows[0].cash < parsed.data.amount) {
      await client.query("ROLLBACK");
      return res.status(400).json({ error: "Insufficient cash" });
    }
    await client.query(
      "UPDATE player_profiles SET cash=cash-$2,bank=bank+$2 WHERE user_id=$1",
      [claims.sub, parsed.data.amount]
    );
    await client.query("COMMIT");
    res.json({ ok: true });
  } catch {
    await client.query("ROLLBACK");
    res.status(500).json({ error: "Transfer failed" });
  } finally {
    client.release();
  }
});

app.post("/api/admin/action", requireAuth, async (req, res) => {
  const claims = (req as Request & { claims: Claims }).claims;
  if (claims.adminLevel < 1) return res.status(403).json({ error: "Admin permission required" });
  const schema = z.object({
    action: z.enum(["kick", "ban", "grant_cash"]),
    targetUsername: z.string().regex(/^[a-zA-Z0-9_]{3,24}$/),
    amount: z.number().int().positive().max(10000000).optional()
  });
  const parsed = schema.safeParse(req.body);
  if (!parsed.success) return res.status(400).json({ error: "Invalid admin action" });
  const target = await pool.query("SELECT id,username FROM users WHERE username=$1", [parsed.data.targetUsername]);
  if (!target.rows[0]) return res.status(404).json({ error: "Target not found" });
  if (parsed.data.action === "grant_cash") {
    if (claims.adminLevel < 2) return res.status(403).json({ error: "Insufficient admin level" });
    await pool.query("UPDATE player_profiles SET cash=cash+$2 WHERE user_id=$1", [target.rows[0].id, parsed.data.amount ?? 0]);
  } else if (parsed.data.action === "kick") {
    sockets.get(target.rows[0].id)?.close(4003, "Kicked by admin");
  } else if (parsed.data.action === "ban") {
    if (claims.adminLevel < 2) return res.status(403).json({ error: "Insufficient admin level" });
    await pool.query("UPDATE users SET banned_at=NOW(),ban_reason='Admin action' WHERE id=$1", [target.rows[0].id]);
    sockets.get(target.rows[0].id)?.close(4004, "Banned by admin");
  }
  await pool.query(
    "INSERT INTO audit_log(actor_id,target_id,action,details) VALUES($1,$2,$3,$4)",
    [claims.sub, target.rows[0].id, parsed.data.action, JSON.stringify({ amount: parsed.data.amount ?? null })]
  );
  res.json({ ok: true, action: parsed.data.action, target: parsed.data.targetUsername });
});

const httpServer = createServer(app);
const wss = new WebSocketServer({ server: httpServer, path: "/ws" });
type Player = { id: string; username: string; position: Vector; yaw: number };
const players = new Map<string, Player>();
const sockets = new Map<string, WebSocket>();

function broadcast(message: object, excludeId?: string) {
  const payload = JSON.stringify(message);
  wss.clients.forEach((socket) => {
    if (socket.readyState !== WebSocket.OPEN) return;
    if (excludeId && sockets.get(excludeId) === socket) return;
    socket.send(payload);
  });
}

function lastPosition(id: string): Vector {
  return players.get(id)?.position ?? { x: 0, y: 0, z: 0 };
}

wss.on("connection", (socket) => {
  let claims: Claims | null = null;
  let playerId: string | null = null;

  socket.on("message", async (raw) => {
    if (raw.toString().length > 4096) return socket.close(1009, "Message too large");
    let message: any;
    try {
      message = JSON.parse(raw.toString());
    } catch {
      return;
    }
    if (message.type === "auth") {
      try {
        claims = jwt.verify(String(message.token), JWT_SECRET) as Claims;
        playerId = claims.sub;
        sockets.set(playerId, socket);
        const profile = await pool.query("SELECT position FROM player_profiles WHERE user_id=$1", [playerId]);
        const position = profile.rows[0]?.position ?? { x: 0, y: 0, z: 0 };
        players.set(playerId, { id: playerId, username: claims.username, position, yaw: 0 });
        socket.send(JSON.stringify({ type: "snapshot", players: [...players.values()] }));
        broadcast({ type: "player_join", player: players.get(playerId) }, playerId);
      } catch {
        socket.close(4001, "Unauthorized");
      }
      return;
    }
    if (!claims || !playerId) return socket.close(4001, "Unauthorized");

    if (message.type === "move") {
      const parsed = z.object({
        x: z.number().finite().min(-100000).max(100000),
        y: z.number().finite().min(-1000).max(100000),
        z: z.number().finite().min(-100000).max(100000),
        yaw: z.number().finite().min(-Math.PI * 2).max(Math.PI * 2)
      }).safeParse(message);
      if (!parsed.success) return;
      const next = { x: parsed.data.x, y: parsed.data.y, z: parsed.data.z };
      const previous = lastPosition(playerId);
      const distance = Math.hypot(next.x - previous.x, next.y - previous.y, next.z - previous.z);
      if (!isServerMovable(previous, next)) return socket.send(JSON.stringify({ type: "correct_position", position: previous }));
      players.set(playerId, { id: playerId, username: claims.username, position: next, yaw: parsed.data.yaw });
      broadcast({ type: "move", id: playerId, position: next, yaw: parsed.data.yaw }, playerId);
    } else if (message.type === "chat") {
      const text = z.string().trim().min(1).max(500).safeParse(message.text);
      if (!text.success) return;
      broadcast({ type: "chat", id: playerId, username: claims.username, text: text.data });
    } else if (message.type === "proximity_chat") {
      const text = z.string().trim().min(1).max(500).safeParse(message.text);
      if (!text.success) return;
      const chatUsername = claims.username;
      const origin = lastPosition(playerId);
      wss.clients.forEach((target) => {
        if (target.readyState !== WebSocket.OPEN) return;
        const targetId = [...sockets.entries()].find(([, socket]) => socket === target)?.[0];
        const targetPosition = targetId ? lastPosition(targetId) : null;
        if (!targetPosition) return;
        if (Math.hypot(origin.x-targetPosition.x, origin.y-targetPosition.y, origin.z-targetPosition.z) <= 50) {
          target.send(JSON.stringify({ type:"proximity_chat", id:playerId, username:chatUsername, text:text.data }));
        }
      });
    } else if (message.type === "vehicle_sync") {
      const parsed = z.object({
        id: z.string().uuid(),
        position: z.object({ x:z.number(), y:z.number(), z:z.number() }),
        rotation: z.object({ x:z.number(), y:z.number(), z:z.number() })
      }).safeParse(message);
      if (!parsed.success) return;
      broadcast({ type:"vehicle_sync", id:parsed.data.id, position:parsed.data.position, rotation:parsed.data.rotation }, playerId);
    }
  });

  socket.on("close", async () => {
    if (!playerId) return;
    const position = lastPosition(playerId);
    players.delete(playerId);
    sockets.delete(playerId);
    await pool.query("UPDATE player_profiles SET position=$2,updated_at=NOW() WHERE user_id=$1", [playerId, position]).catch(() => {});
    broadcast({ type: "player_leave", id: playerId });
  });
});

httpServer.listen(PORT, "0.0.0.0", () => {
  console.log(`BAKU RP server listening on port ${PORT}`);
});
