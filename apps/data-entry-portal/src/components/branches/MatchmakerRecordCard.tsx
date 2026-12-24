import { FormCard, OverflowMenu, StatusBadge } from '@matrimony/ui';
import { matchmakerActionCopy } from '../../constants/matchmakerActionCopy';
import { useMatchmakerCard } from '../../hooks/useMatchmakerCard';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import type { MatchmakerRecordCardProps } from '../../types/MatchmakerRecordCardProps';
import { MatchmakerEditFields } from './MatchmakerEditFields';
import { MatchmakerStatusFields } from './MatchmakerStatusFields';

export function MatchmakerRecordCard(props: MatchmakerRecordCardProps) {
  const card = useMatchmakerCard(props);
  const { record } = props;
  const canManage = useMyPermissionCodes().includes('MATCHMAKER.RECORD.MANAGE') && record.status !== 'Archived';
  const actions = [{ label: 'Change details', onPress: () => card.open('Edit') }, ...record.availableActions.map((action) => ({ label: matchmakerActionCopy[action].label, onPress: () => card.open(action), isDestructive: action === 'Archive' }))];
  return (
    <FormCard title={record.displayName} subtitle={`${record.languages} · ${record.yearsOfExperience} years · ${record.activeCount} of ${record.capacityLimit} members`}>
      <StatusBadge label={record.status} tone={record.status === 'Active' ? 'verified' : record.status === 'Archived' ? 'rejected' : 'pending'} />
      {card.mode === 'Edit' && <MatchmakerEditFields card={card} isBusy={props.records.change.isPending} />}
      {card.mode && card.mode !== 'Edit' && <MatchmakerStatusFields card={card} action={card.mode} isBusy={props.records.change.isPending} />}
      {canManage && !card.mode && <OverflowMenu actions={actions} label={`Manage ${record.displayName}`} title={record.displayName} />}
    </FormCard>
  );
}
