import { ActionRow, FormCard, Notice, describePermissionRecord, shortDate } from '@matrimony/ui';
import type { DeskSectionProps } from '../../types/DeskSectionProps';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import { DeskPermissionForm } from './DeskPermissionForm';

export function DeskPermissionCard({ detail, changes }: DeskSectionProps) {
  const canWithdraw = useMyPermissionCodes().includes('MATCHMAKER.ASSIGNMENT.MANAGE') || detail.canRecordPermission;
  const permission = detail.permission;
  return (
    <FormCard title="Permission" subtitle="What the member lets their matchmaker do in their name.">
      {permission ? <Notice tone="success" title={`Allowed until ${shortDate(permission.expiresOn)}`} message={describePermissionRecord(permission)} /> : <Notice tone="info" title="No permission yet" message={detail.isMine && !detail.canRecordPermission ? 'The member took it back. Only they can give it again, on their Matchmaker page.' : undefined} />}
      {detail.canRecordPermission && <DeskPermissionForm detail={detail} changes={changes} />}
      {permission && canWithdraw && <ActionRow actions={[{ label: 'Withdraw permission', onPress: changes.withdrawPermission, variant: 'ghost' }]} />}
    </FormCard>
  );
}
