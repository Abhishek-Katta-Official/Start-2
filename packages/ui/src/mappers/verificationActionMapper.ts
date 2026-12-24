import type { ActionItem } from '../types/ActionItem';
import type { VerificationChanges } from '../types/VerificationChanges';
import type { VerificationCheckView } from '../types/VerificationCheckView';

export function mapVerificationActions(check: VerificationCheckView, changes: VerificationChanges): ActionItem[] {
  const item = check.latest;
  const can = (action: string) => item?.availableActions.some((available) => available === action) ?? false;
  return [
    ...(check.requestLabel ? [{ label: `${check.requestLabel}: ${check.type.title}`, onPress: () => changes.open('consent'), variant: 'gold' as const }] : []),
    ...(item && can('Submit') ? [{ label: 'Send for review', onPress: () => changes.submit(item), variant: 'gold' as const }] : []),
    ...(item && can('AddEvidence') ? [{ label: 'Choose a document', onPress: () => changes.upload(item), variant: 'secondary' as const }] : []),
    ...(can('Appeal') ? [{ label: 'Ask for a second review', onPress: () => changes.open('appeal'), variant: 'secondary' as const }] : []),
    ...(can('Withdraw') ? [{ label: item?.isCurrent ? 'Remove this check' : 'Withdraw', onPress: () => changes.open('withdraw'), variant: 'ghost' as const }] : []),
  ];
}
