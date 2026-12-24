import { useState } from 'react';
import type { DeskMemberDetail } from '@matrimony/api-client';
import { listProposalCandidates, mapProposalOptions } from '../mappers/proposalCandidateMapper';
import { useCandidateSearch } from './useCandidateSearch';
import { usePublishedProfiles } from './usePublishedProfiles';

export function useProposalForm(detail: DeskMemberDetail) {
  const own = usePublishedProfiles([detail.member.memberUserId]);
  const search = useCandidateSearch(own.published[0]?.gender);
  const [choice, setChoice] = useState<string[]>([]);
  const [reason, setReason] = useState('');
  const options = mapProposalOptions(listProposalCandidates(search.candidates, detail));
  return { own, search, choice, setChoice, reason, setReason, reset: () => [setChoice([]), setReason('')], options, candidate: options.find((option) => option.label === choice[0])?.card };
}
