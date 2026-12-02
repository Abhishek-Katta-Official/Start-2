import { ActionRow, ChoiceChips, DataTable, FormCard, Notice } from '@matrimony/ui';
import { useProfileFieldSettings } from '../../hooks/useProfileFieldSettings';
import { mapProfileFieldRows, profileFieldColumns, profileSections } from '../../mappers/profileSettingsMapper';
import { ProfileFieldOverrideForm } from './ProfileFieldOverrideForm';

export function ProfileFieldSettingsPanel() {
  const settings = useProfileFieldSettings();
  const form = settings.form;
  const scopeNames = form.values.scope === 'Tenant' ? settings.names.tenants.map((tenant) => tenant.name) : settings.names.branches.map((branch) => branch.name);
  return (
    <>
      {settings.change.error && <Notice tone="danger" title={settings.change.error} />}
      <FormCard title="Where the setting applies" subtitle="Platform defaults, then bureau overrides, then branch overrides. A lower level can tighten rules but never loosen them, and private fields such as date of birth, employer, exact income and contact details can never be shown to other members.">
        <ChoiceChips label="Level" options={['Platform', 'Tenant', 'Branch']} selected={[form.values.scope]} onChange={(selected) => form.bind('scope')(selected[0] ?? 'Platform')} />
        {form.values.scope !== 'Platform' && <ChoiceChips label={form.values.scope === 'Tenant' ? 'Bureau' : 'Branch'} options={scopeNames} selected={[form.values.scopeName]} onChange={(selected) => form.bind('scopeName')(selected[0] ?? '')} />}
        <ChoiceChips label="Section" options={profileSections} selected={[form.values.section]} onChange={(selected) => form.bind('section')(selected[0] ?? 'Basic')} />
      </FormCard>
      <DataTable title={`Effective ${form.values.section.toLowerCase()} fields`} columns={profileFieldColumns} rows={mapProfileFieldRows(settings.configuration.data?.effective ?? [], settings.configuration.data?.overrides ?? [], form.values.section, settings.pick)} emptyMessage="Choose a bureau or branch first." hasStatusColumn={false} />
      <ProfileFieldOverrideForm form={form} />
      <ActionRow actions={[{ label: settings.change.isBusy ? 'Saving…' : `Save override for ${form.values.fieldCode}`, onPress: settings.save }, { label: 'Reset to inherited', onPress: settings.reset, variant: 'ghost' }]} />
    </>
  );
}
