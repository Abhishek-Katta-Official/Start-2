import { FormCard, PremiumButton, TextField } from '@matrimony/ui';
import type { RejectionFormProps } from '../types/RejectionFormProps';

export function RejectionForm({ rejection, onSubmit }: RejectionFormProps) {
  return (
    <FormCard title="Reason for rejection" subtitle="The member sees this and can fix the profile.">
      <TextField label="Reason" value={rejection.reason} onChangeText={rejection.changeReason} multiline />
      <PremiumButton label="Send rejection" variant="gold" onPress={onSubmit} />
      <PremiumButton label="Cancel" variant="ghost" onPress={rejection.cancel} />
    </FormCard>
  );
}
