import { toChipLabel } from '../formatting/toChipLabel';

const visibleCount = 2;

export const describeSelection = (selected: readonly string[]) =>
  selected.length === 0
    ? null
    : `${selected.slice(0, visibleCount).map(toChipLabel).join(', ')}${selected.length > visibleCount ? ` +${selected.length - visibleCount}` : ''}`;
