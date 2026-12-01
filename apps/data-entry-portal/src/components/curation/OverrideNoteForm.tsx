import { FormCard, PremiumButton, TextField } from '@matrimony/ui';
import type { OverrideNoteFormProps } from '../../types/OverrideNoteFormProps';

export function OverrideNoteForm({ draft, state, onSubmit }: OverrideNoteFormProps) {
  return (
    <FormCard
      title={draft.kind === 'Include' ? `Recommend ${draft.candidateName}` : `Remove ${draft.candidateName}`}
      subtitle={draft.kind === 'Include' ? 'The member sees this note with the recommendation.' : 'The candidate stops appearing for this member.'}
    >
      <TextField label="Note" value={state.note} onChangeText={state.changeNote} multiline maxLength={1000} />
      <PremiumButton label="Save" variant="gold" onPress={onSubmit} />
      <PremiumButton label="Cancel" variant="ghost" onPress={state.cancel} />
    </FormCard>
  );
}
