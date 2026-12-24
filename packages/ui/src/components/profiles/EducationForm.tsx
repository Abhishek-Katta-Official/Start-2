import { profileOptions } from '../../constants/profileOptions';
import { useEducationForm } from '../../hooks/useEducationForm';
import type { EducationFormProps } from '../../types/EducationFormProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { FormCard } from '../layout/FormCard';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';
import { TextField } from '../inputs/TextField';
import { LabeledSwitch } from '../inputs/LabeledSwitch';

export function EducationForm(props: EducationFormProps) {
  const { form, save, remove } = useEducationForm(props);
  return (
    <FormCard title={props.record ? 'Edit qualification' : 'Add a qualification'} subtitle="Qualifications you enter are not verified until the bureau checks your documents.">
      <SelectField label="Level" options={profileOptions.educationLevels} selected={form.values.level} onChange={form.bind('level')} isRequired />
      <ResponsiveGrid>
        <TextField label="Qualification" value={form.values.qualification} onChangeText={form.bind('qualification')} placeholder="B.Tech" />
        <TextField label="Specialisation" value={form.values.specialization} onChangeText={form.bind('specialization')} />
        <TextField label="Institution" value={form.values.institution} onChangeText={form.bind('institution')} />
        <TextField label="University" value={form.values.university} onChangeText={form.bind('university')} />
        <TextField label="Country" value={form.values.country} onChangeText={form.bind('country')} />
        <TextField label="Completion year" value={form.values.completionYear} onChangeText={form.bind('completionYear')} keyboardType="number-pad" maxLength={4} />
        <TextField label="Display order" value={form.values.displayOrder} onChangeText={form.bind('displayOrder')} keyboardType="number-pad" maxLength={2} />
      </ResponsiveGrid>
      <LabeledSwitch label="Currently studying" value={form.values.isCurrentlyStudying} onChange={form.bind('isCurrentlyStudying')} />
      <LabeledSwitch label="Primary qualification" value={form.values.isPrimary} onChange={form.bind('isPrimary')} />
      <ActionRow actions={[{ label: props.record ? 'Save qualification' : 'Add qualification', onPress: save }, ...(props.record ? [{ label: 'Remove', onPress: () => void remove(), variant: 'ghost' as const }, { label: 'Cancel', onPress: props.onDone, variant: 'secondary' as const }] : [])]} />
    </FormCard>
  );
}
