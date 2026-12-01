import { FormCard, PremiumButton, TextField } from '@matrimony/ui';
import type { InterestDraftFormProps } from '../../types/InterestDraftFormProps';

export function InterestDraftForm({ draft, state, onSubmit }: InterestDraftFormProps) {
  return (
    <FormCard title={`Send an interest to ${draft.candidateName}`} subtitle="Sent on behalf of your member, after their family approved this candidate. It is marked as sent by the matchmaker.">
      <TextField label="Message (optional)" value={state.message} onChangeText={state.changeMessage} multiline maxLength={500} />
      <PremiumButton label="Send interest" variant="gold" onPress={onSubmit} />
      <PremiumButton label="Cancel" variant="ghost" onPress={state.cancel} />
    </FormCard>
  );
}
