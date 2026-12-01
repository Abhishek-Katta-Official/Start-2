import { useState } from 'react';
import type { OverrideDraft } from '../types/OverrideDraft';
import type { OverrideDraftState } from '../types/OverrideDraftState';

export function useOverrideDraft(): OverrideDraftState {
  const [draft, setDraft] = useState<OverrideDraft | null>(null);
  const [note, changeNote] = useState('');
  const cancel = () => {
    setDraft(null);
    changeNote('');
  };
  return { draft, note, changeNote, begin: setDraft, cancel };
}
