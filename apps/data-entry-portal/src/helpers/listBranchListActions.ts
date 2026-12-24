import { router, type Href } from 'expo-router';
import { countLabel, type ActionItem } from '@matrimony/ui';

export const listBranchListActions = (codes: readonly string[], waitingCount: number): ActionItem[] => [
  { label: waitingCount > 0 ? countLabel(waitingCount, 'move to look at', 'moves to look at') : 'Moves', onPress: () => router.push('/branches/moves' as Href), variant: 'secondary' },
  ...(codes.includes('BRANCH.CREATE') ? [{ label: 'Add branch', onPress: () => router.push('/branches/new' as Href), variant: 'primary' as const }] : []),
];
