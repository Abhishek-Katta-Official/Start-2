import { humanize } from '@matrimony/ui';

export function fromHumanized(values: readonly string[], labels: readonly string[]): string | null {
  return values.find((value) => labels.includes(humanize(value))) ?? null;
}
