CREATE TABLE IF NOT EXISTS users (
  id UUID PRIMARY KEY,
  username VARCHAR(24) UNIQUE NOT NULL,
  password_hash TEXT NOT NULL,
  role VARCHAR(16) NOT NULL DEFAULT 'player',
  admin_level INTEGER NOT NULL DEFAULT 0,
  banned_at TIMESTAMPTZ,
  ban_reason TEXT,
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS player_profiles (
  user_id UUID PRIMARY KEY REFERENCES users(id) ON DELETE CASCADE,
  display_name VARCHAR(24) NOT NULL,
  cash BIGINT NOT NULL DEFAULT 5000 CHECK (cash >= 0),
  bank BIGINT NOT NULL DEFAULT 25000 CHECK (bank >= 0),
  level INTEGER NOT NULL DEFAULT 1 CHECK (level >= 1),
  experience INTEGER NOT NULL DEFAULT 0,
  position JSONB NOT NULL DEFAULT '{"x":0,"y":0,"z":0}',
  character JSONB NOT NULL DEFAULT '{"skin":0,"hair":0,"clothing":0}',
  inventory JSONB NOT NULL DEFAULT '[]',
  updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS vehicles (
  id UUID PRIMARY KEY,
  owner_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  model VARCHAR(64) NOT NULL,
  plate VARCHAR(16) UNIQUE NOT NULL,
  position JSONB NOT NULL DEFAULT '{"x":0,"y":0,"z":0}',
  rotation JSONB NOT NULL DEFAULT '{"x":0,"y":0,"z":0}',
  fuel REAL NOT NULL DEFAULT 100 CHECK (fuel >= 0),
  is_locked BOOLEAN NOT NULL DEFAULT TRUE,
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS audit_log (
  id BIGSERIAL PRIMARY KEY,
  actor_id UUID REFERENCES users(id),
  action VARCHAR(64) NOT NULL,
  target_id UUID,
  details JSONB NOT NULL DEFAULT '{}',
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
