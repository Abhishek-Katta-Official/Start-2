import { FormSection, SelectField, TextField } from '@matrimony/ui';
import { branchKinds } from '../../constants/branchKinds';
import type { BranchFieldsProps } from '../../types/BranchFieldsProps';

export function BranchFields({ form }: BranchFieldsProps) {
  return (
    <>
      <FormSection title="What members see">
        <TextField label="Branch name" value={form.values.name} onChangeText={form.bind('name')} hint="For example Warangal - Hanamkonda." maxLength={150} isRequired />
        <TextField label="City" value={form.values.city} onChangeText={form.bind('city')} maxLength={100} isRequired />
        <TextField label="Address" value={form.values.address} onChangeText={form.bind('address')} maxLength={300} isRequired />
        <TextField label="Phone" value={form.values.phoneNumber} onChangeText={form.bind('phoneNumber')} keyboardType="phone-pad" maxLength={20} isRequired />
        <TextField label="Email" value={form.values.email} onChangeText={form.bind('email')} keyboardType="email-address" maxLength={200} />
      </FormSection>
      <FormSection title="How the bureau uses it">
        <SelectField label="Kind of branch" options={branchKinds.map((kind) => kind.title)} selected={[form.values.kind]} onChange={(selected) => form.bind('kind')(selected[0] ?? form.values.kind)} isRequired />
        <TextField label="Time zone" value={form.values.timeZoneId} onChangeText={form.bind('timeZoneId')} hint="Opening hours follow this time zone, for example Asia/Kolkata." maxLength={60} isRequired />
      </FormSection>
    </>
  );
}
