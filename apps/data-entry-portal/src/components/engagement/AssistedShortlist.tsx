import { FormCard, Notice, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeShortlistEntry } from '../../mappers/engagementMapper';
import type { AssistedShortlistProps } from '../../types/AssistedShortlistProps';

export function AssistedShortlist({ entries, limit, onRemove, onSend, canSend, canShortlist }: AssistedShortlistProps) {
  return (
    <FormCard title={canShortlist ? `Shortlist (${entries.length} of ${limit})` : 'Shortlist'} subtitle={canShortlist ? 'Private to the member and you; candidates are never notified.' : 'You need permission to see or change this shortlist.'}>
      {canShortlist && entries.length === 0 && <Notice tone="info" title="No shortlisted profiles yet" />}
      {entries.map((entry) => (
        <ProfileSummaryCard key={entry.id} name={entry.displayName} initials={entry.initials} meta={describeShortlistEntry(entry)} matchLabel={entry.note ? `“${entry.note}”` : undefined}>
          <PremiumButton label="Send interest" variant="gold" isDisabled={!canSend} onPress={() => onSend(entry)} />
          <PremiumButton label="Remove" variant="ghost" onPress={() => onRemove(entry.candidateUserId)} />
        </ProfileSummaryCard>
      ))}
    </FormCard>
  );
}
