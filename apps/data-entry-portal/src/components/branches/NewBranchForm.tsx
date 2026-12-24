import { FormCard, FormSection, Notice, PremiumButton, SelectField, TextField, describeError } from '@matrimony/ui';
import { useNewBranch } from '../../hooks/useNewBranch';
import { BranchFields } from './BranchFields';

export function NewBranchForm() {
  const { form, tenantNames, create } = useNewBranch();
  return (
    <FormCard title="New branch" subtitle="It starts as a draft. Members see it after you open it.">
      {create.error && <Notice tone="danger" title={describeError(create.error) ?? 'The branch could not be added.'} />}
      <FormSection title="Branch">
        {tenantNames.length > 1 && <SelectField label="Bureau" options={tenantNames} selected={form.values.tenantName ? [form.values.tenantName] : []} onChange={(selected) => form.bind('tenantName')(selected[0] ?? '')} isRequired />}
        <TextField label="Branch code" value={form.values.code} onChangeText={form.bind('code')} hint="2 to 10 letters or digits, for example WGL. It can't change later." maxLength={10} isRequired />
      </FormSection>
      <BranchFields form={form} />
      <PremiumButton label="Add branch" variant="primary" isDisabled={create.isPending} onPress={() => create.mutate()} />
    </FormCard>
  );
}
