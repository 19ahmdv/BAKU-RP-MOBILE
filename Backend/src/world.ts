export type Vector = { x: number; y: number; z: number };

export function distance(a: Vector, b: Vector): number {
  return Math.hypot(a.x - b.x, a.y - b.y, a.z - b.z);
}

export function isServerMovable(previous: Vector, next: Vector, maxDistance = 12): boolean {
  return distance(previous, next) <= maxDistance;
}
