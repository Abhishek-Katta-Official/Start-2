export function humanize(value: string): string {
  return value
    .replace(/_/g, ' ')
    .replace(/([a-z])([A-Z])(?=[a-z])/g, '$1 $2')
    .replace(/\b\w/g, (letter) => letter.toUpperCase());
}
