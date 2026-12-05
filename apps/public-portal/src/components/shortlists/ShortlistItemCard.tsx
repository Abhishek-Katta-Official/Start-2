import { useState } from 'react';
import { ActionRow, ChoiceChips, Notice, ProfileSummaryCard, describeError } from '@matrimony/ui';
import { shortlistOptions } from '../../constants/shortlistOptions';
import { fromHumanized } from '../../helpers/fromHumanized';
import { toHumanizedOptions } from '../../helpers/toHumanizedOptions';
import { toHumanizedSelection } from '../../helpers/toHumanizedSelection';
import { useShortlistItemChanges } from '../../hooks/useShortlistItemChanges';
import { describeItemBadges, describeItemLabel, describeItemMeta } from '../../mappers/shortlistMapper';
import type { ShortlistItemCardProps } from '../../types/ShortlistItemCardProps';
import { ShortlistItemDetails } from './ShortlistItemDetails';

export function ShortlistItemCard({ item, tags, isSelected, onToggleCompare }: ShortlistItemCardProps) {
  const changes = useShortlistItemChanges(item.id);
  const [isExpanded, setIsExpanded] = useState(false);
  const assigned = item.tags.map((tag) => tag.id);
  return (
    <>
      <ProfileSummaryCard name={item.candidate?.displayName ?? 'Not available'} initials={item.candidate?.initials ?? '–'} meta={describeItemMeta(item)} matchLabel={describeItemLabel(item)} badges={describeItemBadges(item)}>
        {changes.error && <Notice tone="danger" title={describeError(changes.error) ?? ''} />}
        <ChoiceChips label="Priority" options={toHumanizedOptions(shortlistOptions.priorities)} selected={toHumanizedSelection(item.priority)} onChange={(next) => changes.update.mutate({ priority: fromHumanized(shortlistOptions.priorities, next) })} />
        <ChoiceChips label="Review status" options={toHumanizedOptions(shortlistOptions.reviewStatuses)} selected={toHumanizedSelection(item.reviewStatus)} onChange={(next) => changes.update.mutate({ reviewStatus: fromHumanized(shortlistOptions.reviewStatuses, next) })} />
        <ChoiceChips label="Tags" allowsMultiple options={tags.map((tag) => tag.name)} selected={item.tags.map((tag) => tag.name)} onChange={(next) => changes.retag.mutate({ previous: assigned, next: tags.filter((tag) => next.includes(tag.name)).map((tag) => tag.id) })} />
        <ActionRow
          actions={[
            { label: isSelected ? 'Remove from compare' : 'Add to compare', onPress: () => onToggleCompare(item.id), variant: 'secondary' },
            { label: isExpanded ? 'Hide notes and reminders' : 'Notes and reminders', onPress: () => setIsExpanded(!isExpanded), variant: 'secondary' },
            { label: 'Remove', onPress: () => changes.remove.mutate(), variant: 'ghost' },
          ]}
        />
      </ProfileSummaryCard>
      {isExpanded && <ShortlistItemDetails itemId={item.id} />}
    </>
  );
}
