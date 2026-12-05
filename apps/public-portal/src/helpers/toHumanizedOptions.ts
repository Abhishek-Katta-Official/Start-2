import { humanize } from '@matrimony/ui';

export function toHumanizedOptions(values: readonly string[]): string[] {
  return values.map(humanize);
}
