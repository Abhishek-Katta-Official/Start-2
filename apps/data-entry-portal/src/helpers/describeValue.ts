import { humanize } from '@matrimony/ui';

const readList = (value: string) => (JSON.parse(value) as string[]).map(humanize).join(', ') || '(none)';

export const describeValue = (value: string | null) =>
  value === null || value === '' ? '(empty)' : value.startsWith('[') ? readList(value) : humanize(value);
