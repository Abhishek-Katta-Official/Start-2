import { useState } from 'react';
import type { InterestDraft } from '../types/InterestDraft';
import type { InterestDraftState } from '../types/InterestDraftState';

export function useInterestDraft(): InterestDraftState {
  const [draft, setDraft] = useState<InterestDraft | null>(null);
  const [message, changeMessage] = useState('');
  const cancel = () => {
    setDraft(null);
    changeMessage('');
  };
  return { draft, message, changeMessage, begin: setDraft, cancel };
}
