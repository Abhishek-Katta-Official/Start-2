import { router } from 'expo-router';
import type { OverflowAction } from '@matrimony/ui';

export function toSearchCandidateMenu(shortlist: () => void, profileId: string | null | undefined): OverflowAction[] {
  const view = profileId ? [{ label: 'View profile', onPress: () => router.navigate({ pathname: '/profile-view/[profileId]', params: { profileId } }) }] : [];
  return [{ label: 'Shortlist', onPress: shortlist }, ...view];
}
