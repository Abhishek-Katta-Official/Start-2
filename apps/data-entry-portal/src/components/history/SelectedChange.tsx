import { ActionRow, FormCard, Notice, StatusPill, describeError } from '@matrimony/ui';
import { useSession } from '@matrimony/api-client';
import { Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { describeFieldLabel } from '../../helpers/describeFieldLabel';
import { describeValue } from '../../helpers/describeValue';
import { isSupervisor } from '../../helpers/isSupervisor';
import { openMember } from '../../helpers/openMember';
import { toFormKey } from '../../helpers/toFormKey';
import { useRevertChange } from '../../hooks/useRevertChange';
import { describeMember } from '../../mappers/historyRowMapper';
import type { SelectedChangeProps } from '../../types/SelectedChangeProps';

export function SelectedChange({ change, context }: SelectedChangeProps) {
  const revert = useRevertChange();
  const supervisor = isSupervisor(useSession()?.user.role);
  const canRevert = supervisor && change?.status === 'Recorded';
  return !change ? (
    <FormCard title="Selected change" subtitle="Choose a change in the list to see it here." />
  ) : (
    <FormCard title={describeFieldLabel(toFormKey(change))} subtitle={describeMember(change.subjectUserId, context)}>
      <Text style={{ ...typography.body, color: colors.text }}>{`${describeValue(change.oldValue)} → ${describeValue(change.newValue)}`}</Text>
      <StatusPill label={change.status === 'Reverted' ? 'Reverted' : 'Saved'} />
      {revert.error && <Notice tone="danger" title={describeError(revert.error) ?? ''} />}
      {!supervisor && <Notice tone="info" title="Only branch admins and platform admins can revert a change." />}
      <ActionRow actions={[
        ...(canRevert ? [{ label: 'Revert this change', onPress: () => revert.mutate(change.id) }] : []),
        { label: 'Open member', onPress: () => openMember(change.subjectUserId), variant: 'secondary' as const },
      ]} />
    </FormCard>
  );
}
