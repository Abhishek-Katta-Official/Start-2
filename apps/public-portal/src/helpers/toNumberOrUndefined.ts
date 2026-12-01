import { toNumberOrNull } from './toNumberOrNull';

export function toNumberOrUndefined(value: string): number | undefined {
  return toNumberOrNull(value) ?? undefined;
}
