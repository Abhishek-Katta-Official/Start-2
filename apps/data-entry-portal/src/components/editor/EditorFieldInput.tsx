import { ChoiceChips, TextField, humanize } from '@matrimony/ui';
import type { EditorFieldInputProps } from '../../types/EditorFieldInputProps';

const keyboardTypes = { number: 'number-pad', date: 'number-pad' } as const;

export function EditorFieldInput({ field, value, isEdited, onChange }: EditorFieldInputProps) {
  return field.kind === 'choice' || field.kind === 'toggle' || field.kind === 'multi' ? (
    <ChoiceChips
      label={field.label}
      options={field.options ?? []}
      selected={Array.isArray(value) ? value : value ? [value] : []}
      onChange={(selected) => onChange(field.kind === 'multi' ? selected : selected[0] ?? '')}
      allowsMultiple={field.kind === 'multi'}
      isRequired={field.isRequired}
      isEdited={isEdited}
    />
  ) : (
    <TextField
      label={field.label}
      value={field.isReadOnly ? humanize(value as string) : (value as string)}
      onChangeText={onChange}
      keyboardType={keyboardTypes[field.kind as keyof typeof keyboardTypes] ?? 'default'}
      multiline={field.kind === 'longText'}
      isRequired={field.isRequired}
      isEdited={isEdited}
      isReadOnly={field.isReadOnly}
    />
  );
}
