import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, describeError } from '@matrimony/ui';
import { useShortlist } from '../../hooks/useShortlist';
import { useShortlistChanges } from '../../hooks/useShortlistChanges';
import { describeShortlistUsage } from '../../mappers/interestInboxMapper';
import { ShortlistCard } from './ShortlistCard';

export function ShortlistTab() {
  const shortlist = useShortlist();
  const { remove } = useShortlistChanges();
  return (
    <>
      {shortlist.isPending && <ActivityIndicator color={colors.primary} />}
      {(shortlist.error ?? remove.error) && <Notice tone="danger" title={describeError(shortlist.error ?? remove.error) ?? ''} />}
      {shortlist.data && <Notice tone="info" title={describeShortlistUsage(shortlist.data)} />}
      {shortlist.data?.items.length === 0 && <Notice tone="info" title="Your shortlist is empty" message="Tap Shortlist on a match or search result to keep it here." />}
      {shortlist.data?.items.map((entry) => (
        <ShortlistCard key={entry.id} entry={entry} onRemove={remove.mutate} />
      ))}
    </>
  );
}
