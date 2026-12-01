import type { OverrideDraft } from './OverrideDraft';
import type { OverrideDraftState } from './OverrideDraftState';

export interface OverrideNoteFormProps {
  draft: OverrideDraft;
  state: OverrideDraftState;
  onSubmit: () => void;
}
