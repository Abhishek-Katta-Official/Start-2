import type { InterestDraft } from './InterestDraft';

export interface InterestDraftState {
  draft: InterestDraft | null;
  message: string;
  changeMessage: (message: string) => void;
  begin: (draft: InterestDraft) => void;
  cancel: () => void;
}
