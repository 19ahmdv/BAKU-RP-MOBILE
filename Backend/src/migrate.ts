import "dotenv/config";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import pg from "pg";

const here = path.dirname(fileURLToPath(import.meta.url));
const migration = path.resolve(here, "../../Database/migrations/001_initial.sql");
const sql = fs.readFileSync(migration, "utf8");
const pool = new pg.Pool({ connectionString: process.env.DATABASE_URL });

try {
  await pool.query(sql);
  console.log("Database migration completed");
} finally {
  await pool.end();
}
