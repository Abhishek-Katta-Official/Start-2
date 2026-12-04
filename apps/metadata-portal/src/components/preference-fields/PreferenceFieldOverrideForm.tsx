import { ChoiceChips, FormCard, FormSection, TextField } from '@matrimony/ui';
import { triState } from '../../mappers/memberSettingsMapper';
import type { PreferenceFieldOverrideFormProps } from '../../types/PreferenceFieldOverrideFormProps';

export function PreferenceFieldOverrideForm({ form, inherited }: PreferenceFieldOverrideFormProps) {
  const tri = (key: 'visible' | 'enabled' | 'required' | 'searchable' | 'scorable') => (selected: string[]) => form.bind(key)(selected[0] ?? 'Inherit');
  return (
    <FormCard title={`Override ${form.values.fieldCode}`} subtitle={inherited ? `From the level above: ${inherited.label} · modes ${inherited.modes.join(', ')}${inherited.isLockedOff ? ' · turned off above' : ''}` : 'Pick a row above to load its override.'}>
      <FormSection title="Presentation">
        <TextField label="Label" value={form.values.label} onChangeText={form.bind('label')} />
        <TextField label="Help text" value={form.values.helpText} onChangeText={form.bind('helpText')} />
        <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" />
      </FormSection>
      <FormSection title="Availability">
        <ChoiceChips label="Visible" options={triState} selected={[form.values.visible]} onChange={tri('visible')} />
        <ChoiceChips label="Enabled" options={triState} selected={[form.values.enabled]} onChange={tri('enabled')} />
        <ChoiceChips label="Required before activation" options={triState} selected={[form.values.required]} onChange={tri('required')} />
        <ChoiceChips label="Used by Search" options={triState} selected={[form.values.searchable]} onChange={tri('searchable')} />
        <ChoiceChips label="Used by Matching" options={triState} selected={[form.values.scorable]} onChange={tri('scorable')} />
      </FormSection>
      <FormSection title="Matching modes and limits">
        <ChoiceChips label="Allowed modes (none = inherit)" options={inherited?.modes ?? []} selected={form.values.modes} onChange={form.bind('modes')} allowsMultiple />
        <ChoiceChips label="Default mode" options={inherited?.modes ?? []} selected={form.values.defaultMode ? [form.values.defaultMode] : []} onChange={(selected) => form.bind('defaultMode')(selected[0] ?? '')} />
        <TextField label="Minimum value" value={form.values.minValue} onChangeText={form.bind('minValue')} keyboardType="number-pad" />
        <TextField label="Maximum value" value={form.values.maxValue} onChangeText={form.bind('maxValue')} keyboardType="number-pad" />
        <TextField label="Change summary" value={form.values.summary} onChangeText={form.bind('summary')} hint="Recorded in the configuration history." />
      </FormSection>
    </FormCard>
  );
}
