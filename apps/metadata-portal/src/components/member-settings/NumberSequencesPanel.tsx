import { ActionRow, ChoiceChips, DataTable, FormCard, FormSection, Notice, TextField } from '@matrimony/ui';
import { useNumberSequences } from '../../hooks/useNumberSequences';
import { mapSequenceRows } from '../../mappers/memberSettingsMapper';

export function NumberSequencesPanel() {
  const numbers = useNumberSequences();
  const form = numbers.form;
  return (
    <>
      {numbers.change.error && <Notice tone="danger" title={numbers.change.error} />}
      <Notice tone="info" title="How numbers are chosen" message="A branch sequence wins over the bureau sequence, which wins over the platform sequence. Numbers are issued atomically and never reused; issued numbers never change." />
      <DataTable title="Number sequences" columns={['Scope', 'Prefix', 'Issued', 'Next number', 'Reset', 'Status']} rows={mapSequenceRows(numbers.sequences.data ?? [], numbers.names, numbers.select)} />
      <FormCard title={form.values.id ? `Edit ${form.values.prefix}` : 'New sequence'} subtitle="Activating a sequence deactivates the other sequence of the same scope.">
        <FormSection title="Sequence">
          <ChoiceChips label="Scope" options={['Platform', ...numbers.names.tenants.map((tenant) => tenant.name), ...numbers.names.branches.map((branch) => branch.name)]} selected={[form.values.scope]} onChange={(selected) => form.bind('scope')(selected[0] ?? 'Platform')} />
          <TextField label="Prefix" value={form.values.prefix} onChangeText={form.bind('prefix')} placeholder="HYD-MBR" isRequired />
          <TextField label="Number length" value={form.values.numberLength} onChangeText={form.bind('numberLength')} keyboardType="number-pad" />
          <ChoiceChips label="Reset" options={['Never', 'Yearly']} selected={[form.values.resetPeriod]} onChange={(selected) => form.bind('resetPeriod')(selected[0] ?? 'Never')} />
          <ChoiceChips label="Active" options={['Yes', 'No']} selected={[form.values.isActive]} onChange={(selected) => form.bind('isActive')(selected[0] ?? 'Yes')} />
        </FormSection>
        <ActionRow actions={[{ label: numbers.change.isBusy ? 'Saving…' : 'Save sequence', onPress: numbers.save }]} />
      </FormCard>
    </>
  );
}
