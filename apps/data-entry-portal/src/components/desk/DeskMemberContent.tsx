import { MatchmakerActivityList, MatchmakerPastList, Notice, describeError } from '@matrimony/ui';
import { useDeskChanges } from '../../hooks/useDeskChanges';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import type { DeskMemberContentProps } from '../../types/DeskMemberContentProps';
import { DeskMemberSummary } from './DeskMemberSummary';
import { DeskPermissionCard } from './DeskPermissionCard';
import { DeskProposalList } from './DeskProposalList';
import { DeskProposeCard } from './DeskProposeCard';
import { DeskReassignCard } from './DeskReassignCard';

export function DeskMemberContent({ detail }: DeskMemberContentProps) {
  const changes = useDeskChanges(detail.member.memberUserId);
  const canAssign = useMyPermissionCodes().includes('MATCHMAKER.ASSIGNMENT.MANAGE');
  return (
    <>
      {!!changes.error && <Notice tone="danger" title={describeError(changes.error) ?? ''} />}
      <DeskMemberSummary detail={detail} />
      <DeskPermissionCard key={detail.permission?.id ?? 'none'} detail={detail} changes={changes} />
      {detail.isMine && <DeskProposeCard detail={detail} changes={changes} />}
      <DeskProposalList detail={detail} changes={changes} />
      <MatchmakerActivityList activity={detail.activity} />
      <MatchmakerPastList assignments={detail.pastAssignments} />
      {canAssign && <DeskReassignCard detail={detail} changes={changes} />}
    </>
  );
}
