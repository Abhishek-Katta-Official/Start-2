import { ChoiceChips, FormCard, Notice, PremiumButton, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useStartMember } from '../../hooks/useStartMember';

export function StartProfileCard() {
  const form = useFormState({ profileFor: ['Myself'] });
  const starter = useStartMember();
  return (
    <FormCard title="Who is this profile for?" subtitle="Parents and relatives can create a profile on behalf of the candidate.">
      <ChoiceChips label="Profile for" options={profileOptions.profileFor} selected={form.values.profileFor} onChange={form.bind('profileFor')} />
      {starter.error && <Notice tone="danger" title={describeError(starter.error) ?? ''} />}
      <PremiumButton label="Start my profile" onPress={() => starter.mutate(form.values.profileFor[0] ?? 'Myself')} />
    </FormCard>
  );
}
