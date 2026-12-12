import type { InterestActionOption } from '../types/InterestActionOption';

export function describeInterestActionLabel(option: InterestActionOption, personName: string): string {
  return `${option.label}: ${personName}`;
}
