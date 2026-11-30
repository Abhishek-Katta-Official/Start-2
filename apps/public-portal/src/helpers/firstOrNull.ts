export function firstOrNull(values: readonly string[]): string | null {
  return values[0] ?? null;
}
