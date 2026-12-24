import { Notice, describeError } from '@matrimony/ui';
import { useCandidateSearch } from '../../hooks/useCandidateSearch';
import { useInterestDraft } from '../../hooks/useInterestDraft';
import { useMemberEngagement } from '../../hooks/useMemberEngagement';
import { describeAssistedUsage, listEngageableCandidates, mapAssistedSendRequest } from '../../mappers/engagementMapper';
import type { MemberEngagementProps } from '../../types/MemberEngagementProps';
import { AssistedInterestList } from './AssistedInterestList';
import { AssistedShortlist } from './AssistedShortlist';
import { EngageableCandidates } from './EngageableCandidates';
import { InterestDraftForm } from './InterestDraftForm';
import { PermissionNeededNotice } from './PermissionNeededNotice';

export function MemberEngagement({ member }: MemberEngagementProps) {
  const { interests, permission, shortlist, add, remove, error, needsPermission } = useMemberEngagement(member.userId);
  const search = useCandidateSearch(member.gender);
  const state = useInterestDraft();
  const submit = () => state.draft && interests.send.mutate(mapAssistedSendRequest(state.draft, state.message), { onSuccess: state.cancel });
  return (
    <>
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      {needsPermission && <PermissionNeededNotice memberUserId={member.userId} />}
      {interests.inbox.data && <Notice tone="info" title={describeAssistedUsage(interests.inbox.data)} />}
      {state.draft && <InterestDraftForm draft={state.draft} state={state} onSubmit={submit} />}
      <AssistedInterestList title="Received" subtitle="Accept or decline after talking to the member's family." interests={interests.inbox.data?.received ?? []} onAct={interests.onAct} blockedActions={permission.blockedActions} />
      <AssistedInterestList title="Sent" subtitle="Interests sent by the member or by you on their behalf." interests={interests.inbox.data?.sent ?? []} onAct={interests.onAct} blockedActions={permission.blockedActions} />
      <AssistedShortlist
        canSend={permission.canSend}
        canShortlist={permission.canShortlist}
        entries={shortlist.data?.items ?? []}
        limit={shortlist.data?.limit ?? 0}
        onRemove={remove.mutate}
        onSend={(entry) => state.begin({ candidateUserId: entry.candidateUserId, candidateName: entry.displayName })}
      />
      <EngageableCandidates
        search={search}
        canSend={permission.canSend}
        canShortlist={permission.canShortlist}
        candidates={listEngageableCandidates(search.candidates, interests.inbox.data)}
        onShortlist={(card) => add.mutate({ candidateUserId: card.ownerUserId, note: null })}
        onSend={(card) => state.begin({ candidateUserId: card.ownerUserId, candidateName: card.displayName })}
      />
    </>
  );
}
