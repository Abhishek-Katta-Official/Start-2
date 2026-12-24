import { FormCard, InterestCard, Notice } from '@matrimony/ui';
import type { AssistedInterestListProps } from '../../types/AssistedInterestListProps';

export function AssistedInterestList({ title, subtitle, interests, onAct, blockedActions }: AssistedInterestListProps) {
  return (
    <FormCard title={title} subtitle={subtitle}>
      {interests.length === 0 && <Notice tone="info" title="Nothing here yet" />}
      {interests.map((interest) => (
        <InterestCard key={interest.id} interest={interest} onAct={onAct} blockedActions={blockedActions} blockedReason="The member has not allowed this." />
      ))}
    </FormCard>
  );
}
