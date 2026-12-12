import type { Interest } from '@matrimony/api-client';
import { mapInterestActionOption } from '../mappers/interestActionMapper';
import type { InterestActionOption } from '../types/InterestActionOption';

export function listInterestActions(interest: Interest): InterestActionOption[] {
  return (interest.availableActions ?? []).map(mapInterestActionOption).filter((option): option is InterestActionOption => Boolean(option));
}
