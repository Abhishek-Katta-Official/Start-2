import { TextField } from '@matrimony/ui';
import type { MatchmakerProfileFieldsProps } from '../../types/MatchmakerProfileFieldsProps';

export function MatchmakerProfileFields({ form }: MatchmakerProfileFieldsProps) {
  return (
    <>
      <TextField label="Name members see" value={form.values.displayName} onChangeText={form.bind('displayName')} maxLength={100} isRequired />
      <TextField label="Languages" value={form.values.languages} onChangeText={form.bind('languages')} placeholder="Telugu, English" maxLength={200} isRequired />
      <TextField label="Years of experience" value={form.values.yearsOfExperience} onChangeText={form.bind('yearsOfExperience')} keyboardType="number-pad" maxLength={2} isRequired />
    </>
  );
}
