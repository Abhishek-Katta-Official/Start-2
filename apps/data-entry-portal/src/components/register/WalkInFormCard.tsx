import { ActionRow, ChoiceChips, FormCard, FormSection, TextField, profileOptions } from '@matrimony/ui';
import { router } from 'expo-router';
import { idOf, nameOf } from '../../helpers/nameOf';
import { listBranchMatchmakers } from '../../mappers/walkInMapper';
import type { WalkInFormCardProps } from '../../types/WalkInFormCardProps';

export function WalkInFormCard({ registration }: WalkInFormCardProps) {
  const { form, bureau, values } = registration;
  const matchmakers = listBranchMatchmakers(bureau, values.branchId);
  return (
    <FormCard title="New member">
      <FormSection title="Account">
        <TextField label="Phone" value={form.values.phoneNumber} onChangeText={form.bind('phoneNumber')} keyboardType="phone-pad" placeholder="+91" isRequired />
        <TextField label="First name" value={form.values.firstName} onChangeText={form.bind('firstName')} isRequired />
        <TextField label="Last name" value={form.values.lastName} onChangeText={form.bind('lastName')} />
        <TextField label="Date of birth (YYYY-MM-DD)" value={form.values.dateOfBirth} onChangeText={form.bind('dateOfBirth')} placeholder="1995-08-14" />
        <ChoiceChips label="Gender" options={profileOptions.genders} selected={form.values.gender ? [form.values.gender] : []} onChange={(selected) => form.bind('gender')(selected[0] ?? '')} />
      </FormSection>
      <FormSection title="Bureau">
        <ChoiceChips label="Branch" options={bureau.branches.map((branch) => branch.name)} selected={nameOf(bureau.branches, values.branchId, (branch) => branch.name)} onChange={(selected) => form.bind('branchId')(idOf(bureau.branches, selected[0], (branch) => branch.name))} isRequired />
        <ChoiceChips label="Assign matchmaker" options={matchmakers.map((matchmaker) => matchmaker.displayName)} selected={nameOf(matchmakers, values.matchmakerId, (matchmaker) => matchmaker.displayName)} onChange={(selected) => form.bind('matchmakerId')(idOf(matchmakers, selected[0], (matchmaker) => matchmaker.displayName))} isRequired />
      </FormSection>
      <FormSection title="Registration">
        <ChoiceChips label={registration.field('memberSourceCode').label} options={(registration.sources.data ?? []).filter((source) => source.isActive).map((source) => source.name)} selected={(registration.sources.data ?? []).filter((source) => source.code === form.values.sourceCode).map((source) => source.name)} onChange={(selected) => form.bind('sourceCode')(registration.sources.data?.find((source) => source.name === selected[0])?.code ?? 'WALK_IN')} isRequired />
        {registration.field('externalMemberReference').visible && <TextField label={registration.field('externalMemberReference').label} value={form.values.externalReference} onChangeText={form.bind('externalReference')} hint={registration.field('externalMemberReference').helpText ?? undefined} placeholder={registration.field('externalMemberReference').placeholder ?? undefined} isRequired={registration.field('externalMemberReference').required} />}
      </FormSection>
      <FormSection title="Consent">
        <ChoiceChips label="Client agreed to the terms and signed the consent form" options={['Yes']} selected={form.values.consent ? [form.values.consent] : []} onChange={(selected) => form.bind('consent')(selected[0] ?? '')} isRequired />
      </FormSection>
      <ActionRow actions={[
        { label: registration.register.isPending ? 'Registering…' : 'Register and continue', onPress: () => registration.register.mutate() },
        { label: 'Cancel', onPress: () => router.back() },
      ]} />
    </FormCard>
  );
}
