import { humanize } from '@matrimony/ui';

export function toHumanizedSelection(value: string | null | undefined): string[] {
  return value ? [humanize(value)] : [];
}
