import { ActivityIndicator } from 'react-native';
import { router } from 'expo-router';
import { ApiError } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { Notice, PremiumButton, countLabel } from '@matrimony/ui';
import type { SearchResultsProps } from '../../types/SearchResultsProps';
import { SearchResultCard } from './SearchResultCard';

export function SearchResults({ search }: SearchResultsProps) {
  const error = search.error instanceof ApiError ? search.error : null;
  const needsUpgrade = error?.code === 'search.upgrade_required';
  return (
    <>
      {search.isPending && <ActivityIndicator color={colors.primary} />}
      {error && <Notice tone={needsUpgrade ? 'warning' : 'danger'} title={error.message} />}
      {needsUpgrade && <PremiumButton label="See plans" variant="gold" onPress={() => router.navigate('/plans')} />}
      {search.data && <Notice tone="info" title={countLabel(search.data.totalCount, 'profile found', 'profiles found')} />}
      {search.data?.items.map((card) => (
        <SearchResultCard key={card.id} card={card} />
      ))}
    </>
  );
}
