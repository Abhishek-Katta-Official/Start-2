import { ChoiceChips, FormCard, FormSection, TextField } from '@matrimony/ui';
import { triState } from '../../mappers/memberSettingsMapper';
import type { SearchFieldOverrideFormProps } from '../../types/SearchFieldOverrideFormProps';

export function SearchFieldOverrideForm({ form, current }: SearchFieldOverrideFormProps) {
  const tri = (key: 'visible' | 'enabled') => (selected: string[]) => form.bind(key)(selected[0] ?? 'Inherit');
  return (
    <FormCard title={`Override ${form.values.fieldCode}`} subtitle={current ? `In effect here: ${current.label} · ${current.isEnabled ? 'on' : 'off'} · operators ${current.operators.join(', ')}` : 'Pick a row above to load its override.'}>
      <FormSection title="Presentation">
        <TextField label="Label" value={form.values.label} onChangeText={form.bind('label')} maxLength={150} />
        <TextField label="Help text" value={form.values.helpText} onChangeText={form.bind('helpText')} maxLength={500} />
        <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" />
      </FormSection>
      <FormSection title="Availability and limits">
        <ChoiceChips label="Visible" options={triState} selected={[form.values.visible]} onChange={tri('visible')} />
        <ChoiceChips label="Enabled" options={triState} selected={[form.values.enabled]} onChange={tri('enabled')} />
        <ChoiceChips label="Allowed operators (none = inherit)" options={current?.operators ?? []} selected={form.values.operators} onChange={form.bind('operators')} allowsMultiple />
        <TextField label="Minimum value" value={form.values.minValue} onChangeText={form.bind('minValue')} keyboardType="number-pad" />
        <TextField label="Maximum value" value={form.values.maxValue} onChangeText={form.bind('maxValue')} keyboardType="number-pad" />
      </FormSection>
    </FormCard>
  );
}
