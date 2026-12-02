import { ActionRow, ChoiceChips, DataTable, FormCard, FormSection, Notice, TextField } from '@matrimony/ui';
import { useMemberCatalogue } from '../../hooks/useMemberCatalogue';
import { mapEntryRows } from '../../mappers/memberSettingsMapper';
import type { MemberCataloguePanelProps } from '../../types/MemberCataloguePanelProps';

const categories = ['Business', 'Service', 'Acquisition'];

export function MemberCataloguePanel({ kind }: MemberCataloguePanelProps) {
  const catalogue = useMemberCatalogue(kind);
  const form = catalogue.form;
  return (
    <>
      {catalogue.change.error && <Notice tone="danger" title={catalogue.change.error} />}
      <DataTable title={kind === 'sources' ? 'Registration sources' : 'Member tags'} columns={['Code', 'Name', kind === 'sources' ? 'Order' : 'Category', 'Type', 'Status']} rows={mapEntryRows(catalogue.entries.data ?? [], catalogue.select)} />
      <FormCard title={form.values.id ? `Edit ${form.values.code}` : kind === 'sources' ? 'New source' : 'New tag'} subtitle="System-defined entries keep their code and can't be deactivated. Tags must never describe sensitive personal attributes.">
        <FormSection title="Entry">
          <TextField label="Code" value={form.values.code} onChangeText={form.bind('code')} isReadOnly={Boolean(form.values.id)} isRequired />
          <TextField label="Name" value={form.values.name} onChangeText={form.bind('name')} isRequired />
          <TextField label="Description" value={form.values.description} onChangeText={form.bind('description')} />
          {kind === 'sources'
            ? <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" />
            : <ChoiceChips label="Category" options={categories} selected={[form.values.category]} onChange={(selected) => form.bind('category')(selected[0] ?? 'Business')} />}
          <ChoiceChips label="Active" options={['Yes', 'No']} selected={[form.values.isActive]} onChange={(selected) => form.bind('isActive')(selected[0] ?? 'Yes')} />
        </FormSection>
        <ActionRow actions={[{ label: catalogue.change.isBusy ? 'Saving…' : 'Save', onPress: catalogue.save }, { label: 'New entry', onPress: catalogue.reset, variant: 'ghost' }]} />
      </FormCard>
    </>
  );
}
