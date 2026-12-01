import { FormCard, Notice, PremiumButton, ResponsiveGrid, TextField, describeError, useFormState } from '@matrimony/ui';
import { interestFields, shortlistFields } from '../../constants/engagementFields';
import { useSaveEngagementSettings } from '../../hooks/useSaveEngagementSettings';
import { mapEngagementForm } from '../../mappers/engagementFormMapper';
import type { EngagementSettingsFormProps } from '../../types/EngagementSettingsFormProps';

export function EngagementSettingsForm({ interest, shortlist }: EngagementSettingsFormProps) {
  const form = useFormState(mapEngagementForm(interest, shortlist));
  const saver = useSaveEngagementSettings();
  return (
    <>
      <FormCard title="Interests" subtitle="Unanswered interests expire after the waiting period (a daily job runs at 01:00 UTC). Paid means any active plan except Free.">
        <ResponsiveGrid>
          {interestFields.map((field) => (
            <TextField key={field.key} label={field.label} value={form.values[field.key]} onChangeText={form.bind(field.key)} keyboardType="number-pad" maxLength={4} />
          ))}
        </ResponsiveGrid>
      </FormCard>
      <FormCard title="Shortlist" subtitle="How many profiles a member can keep on their private shortlist.">
        <ResponsiveGrid>
          {shortlistFields.map((field) => (
            <TextField key={field.key} label={field.label} value={form.values[field.key]} onChangeText={form.bind(field.key)} keyboardType="number-pad" maxLength={5} />
          ))}
        </ResponsiveGrid>
        {saver.isSuccess && <Notice tone="success" title="Saved. New limits apply to the next interest or shortlist action." />}
        {saver.error && <Notice tone="danger" title={describeError(saver.error) ?? ''} />}
        <PremiumButton label={saver.isPending ? 'Saving…' : 'Save settings'} variant="gold" onPress={() => saver.mutate(form.values)} />
      </FormCard>
    </>
  );
}
