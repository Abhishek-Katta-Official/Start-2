import type { MatchmakerDaysFieldProps } from '../../types/MatchmakerDaysFieldProps';
import { SelectField } from '../inputs/SelectField';

const toLabel = (days: number) => `${days} days`;

export function MatchmakerDaysField({ options, days, onChange }: MatchmakerDaysFieldProps) {
  return <SelectField label="For how long" options={options.map(toLabel)} selected={[toLabel(days)]} onChange={([label]) => onChange(options.find((option) => toLabel(option) === label) ?? days)} isRequired />;
}
