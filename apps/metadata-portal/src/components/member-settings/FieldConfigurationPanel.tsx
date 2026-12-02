import { ActionRow, ChoiceChips, DataTable, FormCard, FormSection, Notice, TextField } from '@matrimony/ui';
import { useFieldConfiguration } from '../../hooks/useFieldConfiguration';
import { mapFieldRows, triState } from '../../mappers/memberSettingsMapper';

export function FieldConfigurationPanel() {
  const fields = useFieldConfiguration();
  const form = fields.form;
  const scopeNames = form.values.scope === 'Tenant' ? fields.names.tenants.map((tenant) => tenant.name) : fields.names.branches.map((branch) => branch.name);
  return (
    <>
      {fields.change.error && <Notice tone="danger" title={fields.change.error} />}
      <FormCard title="Where the setting applies" subtitle="Platform default, then bureau override, then branch override. A lower level can't loosen a restriction set above it, and member number, status and registration date stay protected.">
        <ChoiceChips label="Level" options={['Platform', 'Tenant', 'Branch']} selected={[form.values.scope]} onChange={(selected) => form.bind('scope')(selected[0] ?? 'Platform')} />
        {form.values.scope !== 'Platform' && <ChoiceChips label={form.values.scope === 'Tenant' ? 'Bureau' : 'Branch'} options={scopeNames} selected={[form.values.scopeName]} onChange={(selected) => form.bind('scopeName')(selected[0] ?? '')} />}
      </FormCard>
      <DataTable title="Effective member fields" columns={['Label', 'Control', 'Required', 'Editable', 'Visibility']} rows={mapFieldRows(fields.effective.data ?? [])} />
      <FormCard title="Override a field">
        <ChoiceChips label="Field" options={(fields.effective.data ?? []).map((field) => field.propertyName)} selected={[form.values.propertyName]} onChange={(selected) => fields.pick(selected[0] ?? 'memberType')} />
        <FormSection title="Presentation">
          <TextField label="Label" value={form.values.label} onChangeText={form.bind('label')} hint="Leave empty to inherit." />
          <TextField label="Help text" value={form.values.helpText} onChangeText={form.bind('helpText')} />
          <TextField label="Placeholder" value={form.values.placeholder} onChangeText={form.bind('placeholder')} />
          <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" />
        </FormSection>
        <FormSection title="Rules">
          <ChoiceChips label="Visible" options={triState} selected={[form.values.visible]} onChange={(selected) => form.bind('visible')(selected[0] ?? 'Inherit')} />
          <ChoiceChips label="Editable" options={triState} selected={[form.values.editable]} onChange={(selected) => form.bind('editable')(selected[0] ?? 'Inherit')} />
          <ChoiceChips label="Required" options={triState} selected={[form.values.required]} onChange={(selected) => form.bind('required')(selected[0] ?? 'Inherit')} />
        </FormSection>
        <ActionRow actions={[{ label: fields.change.isBusy ? 'Saving…' : 'Save override', onPress: fields.save }]} />
      </FormCard>
    </>
  );
}
