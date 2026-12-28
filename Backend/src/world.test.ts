import { describe, expect, it } from "vitest";
import { distance, isServerMovable } from "./world.js";

describe("server-authoritative movement", () => {
  it("calculates 3D distance", () => {
    expect(distance({ x: 0, y: 0, z: 0 }, { x: 3, y: 4, z: 0 })).toBe(5);
  });

  it("accepts normal movement", () => {
    expect(isServerMovable({ x: 0, y: 0, z: 0 }, { x: 5, y: 0, z: 1 })).toBe(true);
  });

  it("rejects teleport-like movement", () => {
    expect(isServerMovable({ x: 0, y: 0, z: 0 }, { x: 100, y: 0, z: 0 })).toBe(false);
  });
});
