import { FormCard, Notice, PremiumButton, SelectField, TextField, describeError } from '@matrimony/ui';
import { useBranchStatus } from '../../hooks/useBranchStatus';
import type { BranchSectionProps } from '../../types/BranchSectionProps';

export function BranchStatusCard({ detail, onSaved }: BranchSectionProps) {
  const status = useBranchStatus({ detail, onSaved });
  const chosen = status.chosen;
  return (
    <FormCard title="Open, pause or close" subtitle={chosen.note}>
      {status.change.error && <Notice tone="danger" title={describeError(status.change.error) ?? 'The status could not be changed.'} />}
      {status.options.length > 1 && <SelectField label="What to do" options={status.options.map((option) => option.label)} selected={[chosen.label]} onChange={(selected) => status.choose(selected[0] ?? chosen.label)} isRequired />}
      {chosen.needsReason && <TextField label="Reason" value={status.reason} onChangeText={status.setReason} hint="Kept in the history. At least 5 characters." multiline maxLength={500} isRequired />}
      <PremiumButton label={chosen.label} variant="secondary" isDisabled={!status.isReady} onPress={status.apply} />
    </FormCard>
  );
}
