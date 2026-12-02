import { router, type Href } from 'expo-router';
import { ActionRow, ChoiceChips, FormCard, Notice, PremiumButton, describeError, profileOptions, useFormState } from '@matrimony/ui';
import { useStartMember } from '../../hooks/useStartMember';
import { startConsentOptions } from '../../mappers/startMembershipMapper';

export function StartProfileCard() {
  const form = useFormState({ profileFor: ['Myself'], consents: [] as string[] });
  const starter = useStartMember();
  return (
    <FormCard title="Who is this profile for?" subtitle="Parents and relatives can create a profile on behalf of the candidate.">
      <ChoiceChips label="Profile for" options={profileOptions.profileFor} selected={form.values.profileFor} onChange={form.bind('profileFor')} />
      {form.values.profileFor[0] !== 'Myself' && <Notice tone="info" title="Want a separate membership for them?" message="A family membership gets its own member number and can later be handed to them. You choose what you may do for them." />}
      {form.values.profileFor[0] !== 'Myself' && <ActionRow actions={[{ label: 'Register a family member instead', onPress: () => router.push('/memberships/new' as Href), variant: 'secondary' }]} />}
      <ChoiceChips label="Consent (terms and privacy are required)" options={startConsentOptions} selected={form.values.consents} onChange={form.bind('consents')} allowsMultiple isRequired />
      {starter.error && <Notice tone="danger" title={describeError(starter.error) ?? ''} />}
      <PremiumButton label="Start my profile" onPress={() => starter.mutate({ profileFor: form.values.profileFor[0] ?? 'Myself', consents: form.values.consents })} />
    </FormCard>
  );
}
