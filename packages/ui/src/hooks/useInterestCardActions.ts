import { useState } from 'react';
import type { Interest, InterestAction, InterestActionRequest } from '@matrimony/api-client';
import { needsInterestSheet } from '../helpers/needsInterestSheet';
import type { InterestCardProps } from '../types/InterestCardProps';

export function useInterestCardActions(interest: Interest, onAct: InterestCardProps['onAct']) {
  const [openAction, setOpenAction] = useState<InterestAction | null>(null);
  const press = (action: InterestAction) => (needsInterestSheet(action) ? setOpenAction(action) : onAct(interest.id, action));
  const confirm = (request: InterestActionRequest) => {
    if (openAction) onAct(interest.id, openAction, request);
    setOpenAction(null);
  };
  return { openAction, press, confirm, close: () => setOpenAction(null) };
}
