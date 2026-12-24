import { ActionRow, Notice } from '@matrimony/ui';
import { openDeskMember } from '../../helpers/openDeskMember';
import type { PermissionNeededNoticeProps } from '../../types/PermissionNeededNoticeProps';

export function PermissionNeededNotice({ memberUserId }: PermissionNeededNoticeProps) {
  return (
    <>
      <Notice tone="warning" title="The member has not allowed some of this" message="Buttons you cannot use are switched off. Ask the member for permission first." />
      <ActionRow actions={[{ label: 'Open permission', onPress: () => openDeskMember(memberUserId), variant: 'secondary' }]} />
    </>
  );
}
