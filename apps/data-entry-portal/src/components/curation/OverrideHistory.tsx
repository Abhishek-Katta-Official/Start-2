import { FormCard, Notice, PremiumButton } from '@matrimony/ui';
import type { OverrideHistoryProps } from '../../types/OverrideHistoryProps';

export function OverrideHistory({ overrides, onUndo }: OverrideHistoryProps) {
  return (
    <FormCard title="Your overrides" subtitle="Adds and removals you made for this member.">
      {overrides.length === 0 && <Notice tone="info" title="No overrides yet" />}
      {overrides.map((item) => (
        <FormCard key={item.id} title={`${item.kind === 'Include' ? 'Added' : 'Removed'} ${item.candidateDisplayName}`} subtitle={item.note}>
          <PremiumButton label="Undo" variant="ghost" onPress={() => onUndo(item.id)} />
        </FormCard>
      ))}
    </FormCard>
  );
}
