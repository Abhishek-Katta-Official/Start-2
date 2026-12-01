export function toChipSelection(value: string | null | undefined): string[] {
  return value ? [value] : [];
}
