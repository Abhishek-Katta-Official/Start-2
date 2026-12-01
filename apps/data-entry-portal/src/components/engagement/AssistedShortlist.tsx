import { FormCard, Notice, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeShortlistEntry } from '../../mappers/engagementMapper';
import type { AssistedShortlistProps } from '../../types/AssistedShortlistProps';

export function AssistedShortlist({ entries, limit, onRemove, onSend }: AssistedShortlistProps) {
  return (
    <FormCard title={`Shortlist (${entries.length} of ${limit})`} subtitle="Private to the member and you; candidates are never notified.">
      {entries.length === 0 && <Notice tone="info" title="No shortlisted profiles yet" />}
      {entries.map((entry) => (
        <ProfileSummaryCard key={entry.id} name={entry.displayName} initials={entry.initials} meta={describeShortlistEntry(entry)} matchLabel={entry.note ? `“${entry.note}”` : undefined}>
          <PremiumButton label="Send interest" variant="gold" onPress={() => onSend(entry)} />
          <PremiumButton label="Remove" variant="ghost" onPress={() => onRemove(entry.candidateUserId)} />
        </ProfileSummaryCard>
      ))}
    </FormCard>
  );
}
