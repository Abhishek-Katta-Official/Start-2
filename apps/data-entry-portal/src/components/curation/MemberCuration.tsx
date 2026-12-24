import { Notice, describeError } from '@matrimony/ui';
import { useCandidateSearch } from '../../hooks/useCandidateSearch';
import { useMemberCuration } from '../../hooks/useMemberCuration';
import { useOverrideDraft } from '../../hooks/useOverrideDraft';
import { listAddableCandidates, mapOverrideRequest } from '../../mappers/curationMapper';
import type { MemberCurationProps } from '../../types/MemberCurationProps';
import { CandidatePicker } from './CandidatePicker';
import { CuratedRecommendations } from './CuratedRecommendations';
import { OverrideHistory } from './OverrideHistory';
import { OverrideNoteForm } from './OverrideNoteForm';

export function MemberCuration({ member }: MemberCurationProps) {
  const curation = useMemberCuration(member.userId);
  const search = useCandidateSearch(member.gender);
  const state = useOverrideDraft();
  const submit = () => state.draft && curation.add.mutate(mapOverrideRequest(member.userId, state.draft, state.note), { onSuccess: state.cancel });
  return (
    <>
      {curation.error && <Notice tone="danger" title={describeError(curation.error) ?? ''} />}
      {state.draft && <OverrideNoteForm draft={state.draft} state={state} onSubmit={submit} />}
      <CuratedRecommendations
        recommendations={curation.recommendations.data ?? []}
        onRemove={(item) => state.begin({ kind: 'Exclude', candidateUserId: item.candidateUserId, candidateName: item.displayName })}
      />
      <CandidatePicker
        search={search}
        candidates={listAddableCandidates(search.candidates, curation.recommendations.data)}
        onAdd={(card) => state.begin({ kind: 'Include', candidateUserId: card.ownerUserId, candidateName: card.displayName })}
      />
      <OverrideHistory overrides={curation.overrides.data ?? []} onUndo={curation.remove.mutate} />
    </>
  );
}
