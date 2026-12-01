export function toTextOrEmpty(value: string | number | null | undefined): string {
  return value == null ? '' : String(value);
}
