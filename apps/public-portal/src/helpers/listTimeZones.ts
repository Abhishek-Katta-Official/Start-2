import { commonTimeZones } from '../constants/commonTimeZones';

export const listTimeZones = (...alwaysListed: (string | null)[]): string[] =>
  [...new Set([...alwaysListed.filter((timeZone) => timeZone !== null), ...commonTimeZones])].sort((left, right) => left.localeCompare(right));
