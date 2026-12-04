import { ActionRow, ChoiceChips, DataTable, FormCard, Notice } from '@matrimony/ui';
import { useSearchFieldSettings } from '../../hooks/useSearchFieldSettings';
import { mapRevisionRows, mapSearchFieldRows, searchFieldColumns, searchSections } from '../../mappers/searchFieldSettingsMapper';
import { SearchFieldOverrideForm } from './SearchFieldOverrideForm';
import { SearchIndexCard } from './SearchIndexCard';

export function SearchFieldSettingsPanel() {
  const settings = useSearchFieldSettings();
  const form = settings.form;
  const scopeNames = form.values.scope === 'Tenant' ? settings.names.tenants.map((tenant) => tenant.name) : settings.names.branches.map((branch) => branch.name);
  return (
    <>
      <SearchIndexCard />
      {settings.change.error && <Notice tone="danger" title={settings.change.error} />}
      <FormCard title="Where the setting applies" subtitle="Platform defaults, then bureau overrides, then branch overrides. A lower level can only narrow: it cannot turn on a filter switched off above, show a hidden filter, allow more operators or widen limits. Only the platform can switch on sensitive filters such as caste and income.">
        <ChoiceChips label="Level" options={['Platform', 'Tenant', 'Branch']} selected={[form.values.scope]} onChange={(selected) => form.bind('scope')(selected[0] ?? 'Platform')} />
        {form.values.scope !== 'Platform' && <ChoiceChips label={form.values.scope === 'Tenant' ? 'Bureau' : 'Branch'} options={scopeNames} selected={[form.values.scopeName]} onChange={(selected) => form.bind('scopeName')(selected[0] ?? '')} />}
        <ChoiceChips label="Section" options={searchSections} selected={[form.values.section]} onChange={(selected) => form.bind('section')(selected[0] ?? 'Basic')} />
      </FormCard>
      <DataTable title={`Effective ${form.values.section.toLowerCase()} filters · revision ${settings.configuration.data?.revision ?? 0}`} columns={searchFieldColumns} rows={mapSearchFieldRows(settings.configuration.data?.fields ?? [], settings.overrides, form.values.section, settings.pick)} emptyMessage="Choose a bureau or branch first." hasStatusColumn={false} />
      <SearchFieldOverrideForm form={form} current={settings.current} />
      <ActionRow actions={[{ label: settings.change.isBusy ? 'Saving…' : `Publish override for ${form.values.fieldCode}`, onPress: settings.save }, { label: 'Reset to inherited', onPress: settings.reset, variant: 'ghost' }]} />
      <DataTable title="Configuration history" columns={['Revision', 'Overrides', 'Published']} rows={mapRevisionRows(settings.revisions.data ?? [])} emptyMessage="No changes at this level yet." hasStatusColumn={false} />
    </>
  );
}
