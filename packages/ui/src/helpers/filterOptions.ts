import { toChipLabel } from '../formatting/toChipLabel';

export const filterOptions = (options: readonly string[], query: string) =>
  query.trim() ? options.filter((option) => toChipLabel(option).toLowerCase().includes(query.trim().toLowerCase())) : options;
