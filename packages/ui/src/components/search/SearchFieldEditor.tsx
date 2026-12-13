import { searchOptions } from '../../constants/searchOptions';
import type { SearchFieldEditorProps } from '../../types/SearchFieldEditorProps';
import { SelectField } from '../inputs/SelectField';
import { TextField } from '../inputs/TextField';
import { mapOptionLabels, mapOptionValues } from '../../mappers/searchOptionMapper';
import { LockedSearchField } from './LockedSearchField';

export function SearchFieldEditor({ field, value, onChange }: SearchFieldEditorProps) {
  const label = field.requiresUpgrade ? `${field.label} (upgrade to use)` : field.label;
  return field.isLocked ? (
    <LockedSearchField field={field} />
  ) : field.dataType === 'Number' ? (
    <>
      <TextField label={`${label} from`} value={value.from} onChangeText={(from) => onChange({ ...value, from })} keyboardType="number-pad" placeholder={field.minValue?.toString()} />
      <TextField label={`${label} to`} value={value.to} onChangeText={(to) => onChange({ ...value, to })} keyboardType="number-pad" placeholder={field.maxValue?.toString()} />
    </>
  ) : field.dataType === 'Boolean' ? (
    <SelectField label={label} options={searchOptions.yesNo} selected={value.values} onChange={(values) => onChange({ ...value, values })} />
  ) : field.options ? (
    <SelectField label={label} options={mapOptionLabels(field, field.options)} selected={mapOptionLabels(field, value.values)} onChange={(labels) => onChange({ ...value, values: mapOptionValues(field, labels) })} allowsMultiple={field.operators.includes('In')} />
  ) : (
    <TextField label={label} value={value.text} onChangeText={(text) => onChange({ ...value, text })} hint={field.helpText ?? 'Separate several values with commas.'} />
  );
}
