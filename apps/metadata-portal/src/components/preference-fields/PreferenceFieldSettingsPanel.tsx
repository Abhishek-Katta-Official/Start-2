import { ActionRow, ChoiceChips, DataTable, FormCard, Notice } from '@matrimony/ui';
import { usePreferenceFieldSettings } from '../../hooks/usePreferenceFieldSettings';
import { mapPreferenceFieldRows, preferenceFieldColumns, preferenceSections } from '../../mappers/preferenceFieldSettingsMapper';
import { PreferenceFieldOverrideForm } from './PreferenceFieldOverrideForm';

export function PreferenceFieldSettingsPanel() {
  const settings = usePreferenceFieldSettings();
  const form = settings.form;
  const scopeNames = form.values.scope === 'Tenant' ? settings.names.tenants.map((tenant) => tenant.name) : settings.names.branches.map((branch) => branch.name);
  return (
    <>
      {settings.change.error && <Notice tone="danger" title={settings.change.error} />}
      <FormCard title="Where the setting applies" subtitle="Platform defaults, then bureau overrides, then branch overrides. A lower level can only narrow: it cannot turn on a field switched off above, allow more match modes, widen limits or turn off a platform field such as age.">
        <ChoiceChips label="Level" options={['Platform', 'Tenant', 'Branch']} selected={[form.values.scope]} onChange={(selected) => form.bind('scope')(selected[0] ?? 'Platform')} />
        {form.values.scope !== 'Platform' && <ChoiceChips label={form.values.scope === 'Tenant' ? 'Bureau' : 'Branch'} options={scopeNames} selected={[form.values.scopeName]} onChange={(selected) => form.bind('scopeName')(selected[0] ?? '')} />}
        <ChoiceChips label="Section" options={preferenceSections} selected={[form.values.section]} onChange={(selected) => form.bind('section')(selected[0] ?? 'Basic')} />
      </FormCard>
      <DataTable title={`Effective ${form.values.section.toLowerCase()} fields · revision ${settings.configuration.data?.revision ?? 0}`} columns={preferenceFieldColumns} rows={mapPreferenceFieldRows(settings.configuration.data?.effective ?? [], settings.configuration.data?.overrides ?? [], form.values.section, settings.pick)} emptyMessage="Choose a bureau or branch first." hasStatusColumn={false} />
      <PreferenceFieldOverrideForm form={form} inherited={settings.inherited} />
      <ActionRow actions={[{ label: settings.change.isBusy ? 'Saving…' : `Publish override for ${form.values.fieldCode}`, onPress: settings.save }, { label: 'Reset to inherited', onPress: settings.reset, variant: 'ghost' }]} />
      <DataTable title="Configuration history" columns={['Revision', 'Summary', 'Published']} rows={(settings.configuration.data?.revisions ?? []).map((revision) => ({ key: String(revision.revision), cells: [`r${revision.revision}`, revision.summary, revision.publishedOn.slice(0, 10)] }))} emptyMessage="No changes at this level yet." hasStatusColumn={false} />
    </>
  );
}
