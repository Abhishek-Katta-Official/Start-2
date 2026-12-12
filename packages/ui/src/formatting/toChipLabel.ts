import { humanize } from './humanize';

const wordSeparator = /\s/;

export function toChipLabel(option: string): string {
  return wordSeparator.test(option.trim()) ? option : humanize(option);
}
