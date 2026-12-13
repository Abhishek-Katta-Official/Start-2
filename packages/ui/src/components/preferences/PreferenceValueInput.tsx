import type { PreferenceValueInputProps } from '../../types/PreferenceValueInputProps';
import { SelectField } from '../inputs/SelectField';
import { TextField } from '../inputs/TextField';

export function PreferenceValueInput({ field, form }: PreferenceValueInputProps) {
  const isRange = ['Integer', 'Decimal', 'Date'].includes(field.dataType);
  const limits = field.minValue !== null || field.maxValue !== null ? `Allowed ${field.minValue ?? '…'} to ${field.maxValue ?? '…'}` : undefined;
  return isRange ? (
    <>
      <TextField label="Minimum" value={form.values.minimum} onChangeText={form.bind('minimum')} keyboardType="number-pad" hint={limits} />
      <TextField label="Maximum" value={form.values.maximum} onChangeText={form.bind('maximum')} keyboardType="number-pad" />
      {field.units.length > 0 && <SelectField label="Currency" options={field.units} selected={[form.values.unit]} onChange={(selected) => form.bind('unit')(selected[0] ?? '')} />}
    </>
  ) : field.dataType === 'Geo' ? (
    <>
      <TextField label="Centre city" value={form.values.text} onChangeText={form.bind('text')} hint={field.suggestions.join(', ')} />
      <TextField label="Radius (km)" value={form.values.maximum} onChangeText={form.bind('maximum')} keyboardType="number-pad" hint={limits} />
    </>
  ) : field.dataType === 'Boolean' ? (
    <SelectField label="Value" options={['true', 'false']} selected={form.values.values} onChange={form.bind('values')} />
  ) : field.options.length > 0 ? (
    <SelectField label="Values" options={field.options} selected={form.values.values} onChange={form.bind('values')} allowsMultiple />
  ) : (
    <TextField label={field.dataType === 'Text' ? 'Notes' : 'Values (separate with commas)'} value={form.values.text} onChangeText={form.bind('text')} multiline={field.dataType === 'Text'} hint={field.suggestions.length > 0 ? `For example: ${field.suggestions.join(', ')}` : undefined} />
  );
}
