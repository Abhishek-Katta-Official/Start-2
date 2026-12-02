import { router, type Href } from 'expo-router';
import { ActionRow, ChoiceChips, FormCard, FormSection, Notice, TextField, describeError } from '@matrimony/ui';
import { familyAccessOptions, familyConsentOptions } from '../../mappers/familyRegistrationMapper';
import type { FamilyRegistrationStepProps } from '../../types/FamilyRegistrationStepProps';

const profileForOptions = ['Son', 'Daughter', 'Brother', 'Sister', 'Relative'];
const relationshipOptions = ['Parent', 'Guardian', 'Representative', 'Other'];

export function FamilyRegistrationStep({ registration }: FamilyRegistrationStepProps) {
  const { form, step, setStep, register } = registration;
  return step === 0 ? (
    <FormCard title="Who is the membership for?" subtitle="They get their own member number. Their biodata is added in the profile afterwards.">
      <FormSection title="Person">
        <TextField label="Their full name" value={form.values.displayName} onChangeText={form.bind('displayName')} isRequired />
        <ChoiceChips label="They are my" options={profileForOptions} selected={[form.values.profileFor]} onChange={(selected) => form.bind('profileFor')(selected[0] ?? 'Relative')} isRequired />
        <ChoiceChips label="I am their" options={relationshipOptions} selected={[form.values.relationship]} onChange={(selected) => form.bind('relationship')(selected[0] ?? 'Other')} isRequired />
      </FormSection>
      <ActionRow actions={[{ label: 'Continue', onPress: () => setStep(1) }]} />
    </FormCard>
  ) : step === 1 ? (
    <FormCard title="What may you do for them?" subtitle="Being a parent or guardian does not grant access by itself. Choose it here; you can change it later.">
      <ChoiceChips label="Your access" options={familyAccessOptions} selected={form.values.access} onChange={form.bind('access')} allowsMultiple />
      <ActionRow actions={[{ label: 'Back', onPress: () => setStep(0), variant: 'ghost' }, { label: 'Continue', onPress: () => setStep(2) }]} />
    </FormCard>
  ) : step === 2 ? (
    <FormCard title="Consent" subtitle="The terms and privacy policy are required. Offers and news are optional and never needed for the service.">
      {register.error && <Notice tone="danger" title={describeError(register.error) ?? ''} />}
      <ChoiceChips label="Consent" options={familyConsentOptions} selected={form.values.consents} onChange={form.bind('consents')} allowsMultiple />
      <ActionRow actions={[{ label: 'Back', onPress: () => setStep(1), variant: 'ghost' }, { label: register.isPending ? 'Creating…' : 'Create membership', onPress: () => register.mutate() }]} />
    </FormCard>
  ) : (
    <FormCard title={`Member number ${register.data?.member.memberNumber ?? ''}`} subtitle="The membership is ready. Open it to invite family members or continue with the profile.">
      <ActionRow actions={[{ label: 'Open membership', onPress: () => router.replace(`/memberships/${register.data?.member.id}` as Href) }, { label: 'All memberships', onPress: () => router.replace('/memberships'), variant: 'ghost' }]} />
    </FormCard>
  );
}
