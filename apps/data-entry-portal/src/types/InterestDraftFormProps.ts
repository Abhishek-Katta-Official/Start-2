import type { InterestDraft } from './InterestDraft';
import type { InterestDraftState } from './InterestDraftState';

export interface InterestDraftFormProps {
  draft: InterestDraft;
  state: InterestDraftState;
  onSubmit: () => void;
}
