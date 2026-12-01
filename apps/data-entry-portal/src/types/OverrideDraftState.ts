import type { OverrideDraft } from './OverrideDraft';

export interface OverrideDraftState {
  draft: OverrideDraft | null;
  note: string;
  changeNote: (note: string) => void;
  begin: (draft: OverrideDraft) => void;
  cancel: () => void;
}
