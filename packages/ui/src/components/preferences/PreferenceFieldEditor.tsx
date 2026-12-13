import { preferenceModeHints } from '../../constants/preferenceModeHints';
import { usePreferenceFieldForm } from '../../hooks/usePreferenceFieldForm';
import { mapPreferenceCriterionInput } from '../../mappers/preferenceFieldMapper';
import type { PreferenceFieldEditorProps } from '../../types/PreferenceFieldEditorProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { PreferenceValueInput } from './PreferenceValueInput';

export function PreferenceFieldEditor({ management, field, criterion }: PreferenceFieldEditorProps) {
  const form = usePreferenceFieldForm(field, criterion);
  const save = () => management.run(() => management.api.saveCriteria([mapPreferenceCriterionInput(field, criterion, form.values)]));
  return (
    <FormCard title={`${field.label}${field.required ? ' *' : ''}`} subtitle={criterion ? `Now: ${criterion.summary}` : field.helpText}>
      <SelectField label="How important is this?" options={field.modes} selected={[form.values.mode]} onChange={(selected) => form.bind('mode')(selected[0] ?? field.defaultMode)} />
      <Notice tone="info" title={preferenceModeHints[form.values.mode] ?? ''} />
      <SelectField label="Answer" options={['Specific', 'NoPreference']} selected={[form.values.answer]} onChange={(selected) => form.bind('answer')(selected[0] ?? 'Specific')} />
      {form.values.answer === 'Specific' && <PreferenceValueInput field={field} form={form} />}
      <SelectField label="Can a matchmaker suggest exceptions?" options={['Yes', 'No']} selected={[form.values.negotiable]} onChange={(selected) => form.bind('negotiable')(selected[0] ?? 'Yes')} />
      <ActionRow actions={[{ label: 'Save', onPress: save }, ...(criterion ? [{ label: 'Remove', onPress: () => management.run(() => management.api.removeCriterion(criterion.id)), variant: 'ghost' as const }] : [])]} />
    </FormCard>
  );
}
