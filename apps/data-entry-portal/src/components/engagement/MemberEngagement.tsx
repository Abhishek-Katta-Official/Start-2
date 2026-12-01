import { Notice, describeError } from '@matrimony/ui';
import { useAssistedInterests } from '../../hooks/useAssistedInterests';
import { useAssistedShortlist } from '../../hooks/useAssistedShortlist';
import { useInterestDraft } from '../../hooks/useInterestDraft';
import { describeAssistedUsage, listEngageableCandidates, mapAssistedSendRequest } from '../../mappers/engagementMapper';
import type { MemberEngagementProps } from '../../types/MemberEngagementProps';
import { AssistedInterestList } from './AssistedInterestList';
import { AssistedShortlist } from './AssistedShortlist';
import { EngageableCandidates } from './EngageableCandidates';
import { InterestDraftForm } from './InterestDraftForm';

export function MemberEngagement({ member, published }: MemberEngagementProps) {
  const interests = useAssistedInterests(member.userId);
  const { shortlist, add, remove } = useAssistedShortlist(member.userId);
  const state = useInterestDraft();
  const submit = () => state.draft && interests.send.mutate(mapAssistedSendRequest(state.draft, state.message), { onSuccess: state.cancel });
  const error = interests.inbox.error ?? interests.act.error ?? interests.send.error ?? shortlist.error ?? add.error ?? remove.error;
  return (
    <>
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      {interests.inbox.data && <Notice tone="info" title={describeAssistedUsage(interests.inbox.data)} />}
      {state.draft && <InterestDraftForm draft={state.draft} state={state} onSubmit={submit} />}
      <AssistedInterestList title="Received" subtitle="Accept or decline after talking to the member's family." interests={interests.inbox.data?.received ?? []} onAct={interests.onAct} />
      <AssistedInterestList title="Sent" subtitle="Interests sent by the member or by you on their behalf." interests={interests.inbox.data?.sent ?? []} onAct={interests.onAct} />
      <AssistedShortlist
        entries={shortlist.data?.items ?? []}
        limit={shortlist.data?.limit ?? 0}
        onRemove={remove.mutate}
        onSend={(entry) => state.begin({ candidateUserId: entry.candidateUserId, candidateName: entry.displayName })}
      />
      <EngageableCandidates
        candidates={listEngageableCandidates(published, member, interests.inbox.data)}
        onShortlist={(card) => add.mutate({ candidateUserId: card.ownerUserId, note: null })}
        onSend={(card) => state.begin({ candidateUserId: card.ownerUserId, candidateName: card.displayName })}
      />
    </>
  );
}
