import { FormCard, Notice, shortDate } from '@matrimony/ui';
import { describeAllowedActions } from '../../mappers/deskMapper';
import type { DeskMemberContentProps } from '../../types/DeskMemberContentProps';

export function DeskMemberSummary({ detail }: DeskMemberContentProps) {
  const member = detail.member;
  return (
    <FormCard title={member.displayName} subtitle={`${member.matchmakerName} has looked after this member since ${shortDate(member.assignedOn)}. May do: ${describeAllowedActions(member, detail.actions)}.`}>
      {member.changeRequestedOn && <Notice tone="warning" title={`Asked for another matchmaker on ${shortDate(member.changeRequestedOn)}`} message={member.changeRequestReason ?? undefined} />}
    </FormCard>
  );
}
