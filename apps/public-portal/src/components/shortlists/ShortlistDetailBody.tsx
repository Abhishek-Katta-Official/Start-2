import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, Notice, describeError } from '@matrimony/ui';
import { useShortlistComparison } from '../../hooks/useShortlistComparison';
import { useShortlistItems } from '../../hooks/useShortlistItems';
import { useShortlistTags } from '../../hooks/useShortlistTags';
import type { ShortlistDetailBodyProps } from '../../types/ShortlistDetailBodyProps';
import { ShortlistComparisonTable } from './ShortlistComparisonTable';
import { ShortlistFilters } from './ShortlistFilters';
import { ShortlistItemCard } from './ShortlistItemCard';

export function ShortlistDetailBody({ shortlistId }: ShortlistDetailBodyProps) {
  const { items, query, setFilter } = useShortlistItems(shortlistId);
  const tags = useShortlistTags().data ?? [];
  const comparison = useShortlistComparison();
  return (
    <>
      {items.isPending && <ActivityIndicator color={colors.primary} />}
      {(items.error ?? comparison.compare.error) && <Notice tone="danger" title={describeError(items.error ?? comparison.compare.error) ?? ''} />}
      {items.data && <Notice tone="info" title={`${items.data.shortlist.name}: ${items.data.totalCount} of ${items.data.limit} profiles`} message="Only you can see this shortlist, its notes, tags and reminders." />}
      <ShortlistFilters query={query} tags={tags} onChange={setFilter} />
      <ActionRow
        actions={[
          { label: `Compare selected (${comparison.selected.length})`, onPress: () => comparison.compare.mutate() },
          { label: 'Clear selection', onPress: comparison.clear, variant: 'ghost' },
        ]}
      />
      {comparison.compare.data && <ShortlistComparisonTable comparison={comparison.compare.data} />}
      {items.data?.items.length === 0 && <Notice tone="info" title="No profiles here yet" message="Shortlist a profile from Matches or Search, or change the filters." />}
      {items.data?.items.map((item) => (
        <ShortlistItemCard key={item.id} item={item} tags={tags} isSelected={comparison.selected.includes(item.id)} onToggleCompare={comparison.toggle} />
      ))}
    </>
  );
}
