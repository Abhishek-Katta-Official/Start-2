import { ChoiceChips, FormCard, FormSection, TextField } from '@matrimony/ui';
import { triState } from '../../mappers/memberSettingsMapper';
import type { ProfileFieldOverrideFormProps } from '../../types/ProfileFieldOverrideFormProps';

export function ProfileFieldOverrideForm({ form }: ProfileFieldOverrideFormProps) {
  const tri = (key: 'visible' | 'editable' | 'required' | 'publiclyVisible' | 'searchable') => (selected: string[]) => form.bind(key)(selected[0] ?? 'Inherit');
  return (
    <FormCard title={`Override ${form.values.fieldCode}`} subtitle="Pick a row above to load its override. Leave a value empty or on Inherit to keep the level above.">
      <FormSection title="Presentation">
        <TextField label="Label" value={form.values.label} onChangeText={form.bind('label')} />
        <TextField label="Help text" value={form.values.helpText} onChangeText={form.bind('helpText')} />
        <TextField label="Placeholder" value={form.values.placeholder} onChangeText={form.bind('placeholder')} />
        <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" />
      </FormSection>
      <FormSection title="Rules">
        <ChoiceChips label="Visible" options={triState} selected={[form.values.visible]} onChange={tri('visible')} />
        <ChoiceChips label="Members can edit" options={triState} selected={[form.values.editable]} onChange={tri('editable')} />
        <ChoiceChips label="Required to submit" options={triState} selected={[form.values.required]} onChange={tri('required')} />
        <ChoiceChips label="Shown to other members" options={triState} selected={[form.values.publiclyVisible]} onChange={tri('publiclyVisible')} />
        <ChoiceChips label="Searchable" options={triState} selected={[form.values.searchable]} onChange={tri('searchable')} />
      </FormSection>
      <FormSection title="Validation">
        <TextField label="Minimum value" value={form.values.minValue} onChangeText={form.bind('minValue')} keyboardType="number-pad" />
        <TextField label="Maximum value" value={form.values.maxValue} onChangeText={form.bind('maxValue')} keyboardType="number-pad" />
        <TextField label="Minimum length" value={form.values.minLength} onChangeText={form.bind('minLength')} keyboardType="number-pad" />
        <TextField label="Maximum length" value={form.values.maxLength} onChangeText={form.bind('maxLength')} keyboardType="number-pad" />
        <TextField label="Pattern (regular expression)" value={form.values.pattern} onChangeText={form.bind('pattern')} hint="Checked on the server with a time limit; at most 200 characters." />
      </FormSection>
    </FormCard>
  );
}
